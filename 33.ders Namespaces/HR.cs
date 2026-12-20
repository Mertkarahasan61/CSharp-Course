namespace HR
{             // Namespace: Class, interface, enum gibi yapıları gruplandırmak ve isim çakışmalarını önlemek için kullanılan bir klasör mantığı.
    public interface IEmployee
    {

    }

    public interface IManager : IEmployee
    {

    }


    public interface IExecutive : IEmployee
    {

    }

    public class Manager : IManager
    {

    }

    public class AsstManager : IManager
    {

    }
    public class Executive : IExecutive
    {

    }
}
