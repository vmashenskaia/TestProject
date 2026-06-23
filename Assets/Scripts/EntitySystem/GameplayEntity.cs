namespace VM.EntitySystem
{
    public class GameplayEntity
    {
        public int Id { get; }
        public GameplayEntityStatus Status { get; private set; }

        public bool IsActive => Status == GameplayEntityStatus.Active;

        public GameplayEntity(int id)
        {
            Id = id;
            Status = GameplayEntityStatus.Active;
        }

        internal void SetStatus(GameplayEntityStatus status)
        {
            Status = status;
        }
    }
}