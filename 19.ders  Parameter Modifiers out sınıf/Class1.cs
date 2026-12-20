namespace _19.ders__Parameter_Modifiers_out_sınıf
{
    
    


        public class Product
        {
            private int productID;
            private string productName;
            private double cost;
            public double cost1;
            public double cost2;
            private double tax;
            private static int TotalNoProducts;
            private int quantitylnStock;

            public const string CategoryName = "Electronic";
            private readonly string dateOfPurchase;

            public Product()
            {
                dateOfPurchase = System.DateTime.Now.ToShortDateString();
            }

            public void SetProductID(int productID)
            {
                this.productID = productID;
            }

            public int GetProductID()
            {
                return productID;
            }

            public void SetProductName(string value)
            {
                productName = value;
            }

            public string GetProductName()
            {
                return productName;
            }

            public void SetCost(double value)
            {
                cost = value;
            }

            public double GetCost()
            {
                return cost;
            }

            public void SetTax(double value)
            {
                tax = value;
            }

            public double GetTax()
            {
                return tax;
            }

            public void CalculateTax(out double percentage)  
            {                                               
                percentage = 10.45;   // p bu değeri alır gene refdeki gibi outda burada değer olmak zorundadır methodda değişecek kesinlikle kural bu
                                      // ref de ise  methodda illaki değişcek diye bir şey yok o yüzden başlangıç değeri zorunlu olucak
                double t;             // out değişkeni önceden dolu da olabilir, boş da olabilir. Ama method çıkmadan önce out parametresine mutlaka yeni bir değer atanmalıdır.

            if (this.cost <= 20000)
                {
                    t = cost * 10 / 1000;
                }
                else
                {
                    t = cost * percentage / 100;
                }

                tax = t;
            }

            public void CalculateTax(double cost, double percentage)
            {
                double t;

                if (cost <= 50000)
                {
                    t = cost * 5 / 1000;
                }
                else
                {
                    t = cost * percentage / 100;
                }

                tax = t;
            }

            public void SetQuantityInStock(int value)
            {
                quantitylnStock = value;
            }

            public int GetQuantityInStock()
            {
                return quantitylnStock;
            }

            public string GetDateOfPurchase()
            {
                return dateOfPurchase;
            }

            public static void SetTotalNoProducts(int value)
            {
                TotalNoProducts = value;
            }

            public static int GetTotalNoProducts()
            {
                return TotalNoProducts;
            }

            public static int GetTotalQuantity(Product product1, Product product2, Product product3)
            {
                return product1.GetQuantityInStock()
                     + product2.GetQuantityInStock()
                     + product3.GetQuantityInStock();
            }
        }

    

}
