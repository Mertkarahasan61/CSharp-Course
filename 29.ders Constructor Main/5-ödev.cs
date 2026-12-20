/*
 : C#’ta constructor nedir?

Constructor, bir class’tan new ile nesne oluşturulduğunda otomatik çalışan özel yapıdır. Adı class ile aynı olur ve return type yazılmaz.

 Constructor’ın amacı nedir?

Temel amacı, nesne oluşturulurken o nesnenin başlangıç değerlerini hazırlamaktır.

Default constructor ile parametreli constructor arasındaki fark nedir?

Default constructor parametre almaz. Class’a hiç constructor yazmazsan compiler sana otomatik bir parametresiz constructor sağlar. Parameterized constructor ise parametre alır:

class Employee
{
}

Employee emp = new Employee();

public Employee(int id, string name)
{
    this.id = id;
    this.name = name;
}




Constructor için hangi access modifier’lar kullanılabilir?

Instance constructor’larda şunları kullanabilirsin:

public
private
protected
internal
protected internal
private protected



Ama static constructor’da access modifier kullanılmaz:



C#’ta object initializer’ın amacı nedir?

Nesne oluştururken erişilebilir field veya property’lere { } içinde başlangıç değeri vermeyi sağlar.

Employee emp = new Employee()
{
    name = "Mert",
    job = "Engineer"
};



C#’ta object initializer nasıl kullanılır?

new ClassName() sonrasında { } açıp field/property değerlerini yazarsın:

Employee emp = new Employee()
{
    empID = 101,
    empName = "Mert",
    job = "Engineer"
};




Object initializer ile constructor arasındaki fark nedir? Hangisini ne zaman kullanmalıyız?

Constructor, nesne oluşturulurken çalışan class’ın içindeki özel yapıdır:

Employee emp = new Employee(101, "Mert");

Burada değerler constructor’a gider.

Object initializer’da ise:

Employee emp = new Employee()
{
    empID = 101,
    empName = "Mert"
};

değerler constructor parametresi değildir; nesne oluşturulduktan sonra field/property’lere atanır.

Eğer bir bilginin nesnenin düzgün oluşması için zorunlu olması gerekiyorsa constructor daha uygundur. İsteğe bağlı değerleri rahat ve okunabilir şekilde vermek için object initializer kullanışlıdır.
    
 
 
 Aynı class için hem constructor hem object initializer kullanılabilir mi?

Evet. Mesela:

Employee emp = new Employee(101)
{
    empName = "Mert",
    job = "Engineer"
};

Burada önce:

new Employee(101)

constructor çalışır.

Sonra:

empName = "Mert"
job = "Engineer"

object initializer tarafından atanır.

Yani ikisini aynı anda kullanabilirsin.



C#’ta ne zaman object initializer yerine constructor kullanmalıyız?

Nesnenin oluşturulabilmesi için bazı değerlerin mutlaka verilmesi gerekiyorsa constructor daha mantıklıdır.

Mesela her Employee mutlaka ID’ye sahip olmak zorundaysa:

public Employee(int id)
{
    this.id = id;
}

Böylece:

new Employee(101);

diyerek ID vermek zorunda kalırsın.

Object initializer ise daha çok isteğe bağlı değerlerde kullanışlıdır.



C# class’ında private constructor oluşturabilir miyim?

Evet:

class Employee
{
    private Employee()
    {
    }
}

Ama dışarıdan:

Employee emp = new Employee(); // ❌

yapamazsın. Çünkü constructor private.

Yani private constructor, dışarıdan bu class’tan doğrudan nesne oluşturulmasını engeller.
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 */