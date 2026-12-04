using System;
using System.IO;
using System.Text;

namespace PandinhaX.Core
{
    // Cada plataforma fornece seu codec JSON. Erros de formato viram SaveDataException.
    public interface IGameSaveCodec
    {
        string Encode(GameSave save);
        GameSave Decode(string json);
    }

    public enum SaveLoadSource { NewGame, Primary, Backup }

    public sealed class SaveLoadResult
    {
        public GameSave Save { get; private set; }
        public SaveLoadSource Source { get; private set; }
        public SaveLoadResult(GameSave save, SaveLoadSource source)
        {
            Save = save;
            Source = source;
        }
    }

    // Uma instância por perfil, utilizada sequencialmente pela thread principal.
    public sealed class LocalSaveStore
    {
        private const int MaxSaveBytes = 4 * 1024 * 1024;
        private readonly string primary;
        private readonly string backup;
        private readonly string temporary;
        private readonly IGameSaveCodec codec;

        public LocalSaveStore(string directory, IGameSaveCodec codec)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Pasta inválida.", nameof(directory));
            this.codec = codec ?? throw new ArgumentNullException(nameof(codec));
            primary = Path.Combine(directory, "pandinha-save.json");
            backup = primary + ".bak";
            temporary = primary + ".tmp";
        }

        public SaveLoadResult Load(long now)
        {
            if (now <= 0) throw new ArgumentOutOfRangeException(nameof(now));
            bool hasPrimary = File.Exists(primary);
            bool hasBackup = File.Exists(backup);
            if (hasPrimary)
            {
                try { return new SaveLoadResult(Read(primary), SaveLoadSource.Primary); }
                catch (SaveDataException) { /* Tentar o backup sem apagar o original. */ }
            }
            if (hasBackup)
            {
                return new SaveLoadResult(Read(backup), SaveLoadSource.Backup);
            }
            // Não iniciar automaticamente um novo jogo quando houver progresso danificado.
            if (hasPrimary || File.Exists(temporary))
                throw new SaveDataException("Progresso não pôde ser recuperado. Preserve os arquivos e tente novamente.");
            return new SaveLoadResult(GameSave.Create(now), SaveLoadSource.NewGame);
        }

        public void Save(GameSave save)
        {
            if (save == null) throw new ArgumentNullException(nameof(save));
            save.Validate();
            string json = codec.Encode(save);
            if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaxSaveBytes)
                throw new SaveDataException("Tamanho de progresso inválido.");
            // Confere o resultado serializado antes de tocar nos arquivos anteriores.
            DecodeValidated(json);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(primary)));

            bool hasPrimary = File.Exists(primary);
            bool hasBackup = File.Exists(backup);
            bool primaryValid = false;
            if (hasPrimary)
            {
                try { Read(primary); primaryValid = true; }
                catch (SaveDataException)
                {
                    if (!hasBackup) throw;
                    Read(backup); // Só reparar quando existe uma cópia válida.
                }
            }
            else if (hasBackup) Read(backup);
            else if (File.Exists(temporary))
                throw new SaveDataException("Existe uma gravação interrompida sem cópia confirmada.");

            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] bytes = new UTF8Encoding(false).GetBytes(json);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (hasPrimary)
            {
                // Se o principal estiver corrompido, não substituir o backup saudável.
                File.Replace(temporary, primary, primaryValid ? backup : null);
            }
            else File.Move(temporary, primary);
            // Se a plataforma não oferecer File.Replace, propagar erro; não apagar
            // o save anterior. A integração Android deverá validar essa operação.
        }

        private GameSave Read(string path)
        {
            if (new FileInfo(path).Length > MaxSaveBytes)
                throw new SaveDataException("Arquivo de progresso acima do limite.");
            return DecodeValidated(File.ReadAllText(path, Encoding.UTF8));
        }

        private GameSave DecodeValidated(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new SaveDataException("Progresso vazio.");
            GameSave save = codec.Decode(json);
            if (save == null) throw new SaveDataException("Progresso vazio ou inválido.");
            save.Validate();
            return save;
        }
    }
}
