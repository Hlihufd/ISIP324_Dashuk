namespace RoguelikeWPF.Models
{
    internal class ArchmageCppBoss : Mage
    {
        public ArchmageCppBoss()
            : base("Архимаг C++", 45, 24, 2.2, 25)
        {
        }

        public override bool IsBoss => true;
    }
}