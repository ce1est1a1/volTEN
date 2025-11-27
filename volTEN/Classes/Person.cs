namespace volTEN.Classes
{
    class Person
    {
        public string Name;
        public string Hobby;

        public Person(string name, string hobby)
        {
            this.Name = name;
            this.Hobby = hobby;
        }

        public void ReactToEvent(string eventName)
        {
            // Сравниваем строки без учета регистра (Игры == игры)
            if (string.Equals(eventName, this.Hobby, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(this.Name + ": О! Это " + eventName + "! Я обязательно пойду.");
            }
            else
            {
                Console.WriteLine(this.Name + ": " + eventName + " - это скучно. Не пойду.");
            }
        }
    }
}
