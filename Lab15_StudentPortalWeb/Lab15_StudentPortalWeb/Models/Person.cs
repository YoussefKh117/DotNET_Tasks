namespace Lab15_StudentPortalWeb.Models
{
    public abstract class Person
    {
        protected string fullName;

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public Person(string fullName)
        {
            this.fullName = fullName;
        }

        public virtual void PrintBasicInfo()
        {
            Console.WriteLine($"Person: {FullName}");
        }

        public abstract string GetRoleDescription();
    }
}