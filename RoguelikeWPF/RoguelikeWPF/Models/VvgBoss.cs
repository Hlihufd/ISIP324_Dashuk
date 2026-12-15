namespace RoguelikeWPF.Models
{
    internal class VvgBoss : Goblin
    {
        public VvgBoss()
            : base("ВВГ", 60, 18, 3.6, 30)
        {
        }

        public override bool IsBoss => true;
    }
}