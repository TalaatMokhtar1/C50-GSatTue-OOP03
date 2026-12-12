namespace Assignment7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // a) What is the difference between Method Overloading and Method Overriding?
            // b) What is the difference between Static Binding and Dynamic Binding?

            // a) الفرق بين Method Overloading و Method Overriding:
            // 1- Method Overloading (Compile-time Polymorphism):
            //    -  عندنا أكتر من method بنفس الاسم (غالباً في نفس الكلاس) بس الـ Parameters مختلفة في العدد أو النوع أو الترتيب.
            //    - مش محتاج Inheritance ولا كلمات virtual/override، ومالوش علاقة بالـ Return Type لوحده.
            //    - بيتحدد أنهي method هتتنفذ وقت الـ Compile Time (Static Binding).

            // 2- Method Overriding (Run-time Polymorphism):
            //    - إعادة كتابة تنفيذ method موروثة من الParent class جوا ال Child class بنفس الاسم ونفس ال Parameters ونفس الـ Return Type.
            //    - لازم يكون فيه Inheritance، والميثود في الـ Parent تكون virtual وفي الChild تكون override
            //    - بيتحدد أنهي method هتتنفذ وقت الـ Run Time (Dynamic Binding) حسب نوع ال Object الحقيقي

            // b) الفرق بين Static Binding و Dynamic Binding:
            // 1- Static Binding (Early Binding / Compile-time Binding):
            //    - ال Compiler بيحدد أنهي method هتتنفذ وقت الترجمة (Compile Time) بناءً على نوع الـ Reference (المتغير) مش نوع الـ Object.
            //    - بيحصل في Method Overloading، وال non-virtual methods، وكمان لما نستخدم كلمة new (Method Hiding).
            //
            // 2- Dynamic Binding (Late Binding / Run-time Binding):
            //    - ال CLR بيحدد أنهي method هتتنفذ وقت التشغيل (Run Time) بناءً على نوع الـ Object الحقيقي اللي موجود في ال Heap.
            //    - بيحصل مع ال virtual / override methods

            #endregion

            #region Question 2
            // a) What is the purpose of the sealed keyword when applied to a class?
            // b) What is the difference between a sealed class and a sealed method?
            // c) Can a sealed method be overridden? Why?

            // a) الغرض من كلمة sealed لما تتحط على class:
            //    - بتمنع أي class تاني إنه يورث من الكلاس ده (بتقفل سلسلة الوراثة).
            //    - بنستخدمها لما نكون عايزين نحمي تصميم الكلاس ونمنع أي تعديل على سلوكه بالوراثة، وكمان بتدي تحسين بسيط في الأداء.

            // b) الفرق بين Sealed Class و Sealed Method:
            //    - Sealed Class: بيمنع الوراثة من الكلاس بالكامل (محدش يقدر يعمل Child class منه، زي CompletedShipment).
            //    - Sealed Method: بيسمح للكلاس إنه يتورث منه عادي، لكن بيمنع الـ Child classes اللي بعده إنها تعمل override للميثود دي تحديداً، ولازم تتكتب مع override 

            // c) 
            //    - لأ، مينفعش، والـ Compiler هيطلع Compile-time Error.
            //    - السبب: إن كلمة sealed على method معمولة مخصوص عشان توقّف ال Overriding عند المستوى ده وتثبت التنفيذ بتاع الميثود لأي كلاس هيورث بعدها.
            #endregion

            #region Question 8 — Part 02 (10)
            // 10 - Main() Checklist (a - l)

            // a. Create a Driver.
            Driver driver = new Driver(1, "Talaat MO", "01012345678");

            // b. Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter("Cairo Main Center");

            // c. Assign the Driver to the DeliveryCenter. (Aggregation)
            center.Driver = driver;

            // d. Create one StandardShipment.
            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // e. Create one ExpressShipment.
            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                new DeliveryAddress("Mansoura", "Hay El-Gamaa Street", 50),
                30);

            // f. Create one InternationalShipment.
            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                new DeliveryAddress("Alexandria", "Corniche Street", 22),
                "Germany",
                100);

            // g. Add all shipments to the DeliveryCenter.
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            // h. Print all shipments using PrintAllShipments().
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine("==========================================");
            Shipment[] shipmentsArray = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment s in shipmentsArray)
            {
                Console.WriteLine();
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }

            // l. Demonstrate the sealed class and sealed method.
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Sealed Class & Sealed Method Demo...");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // 1) Sealed Class: نقدر نعمل object منه عادي لكن ممنوع أي كلاس يورث منه
            CompletedShipment completedShipment = new CompletedShipment(
                "SH004",
                "Monitor",
                4,
                70,
                new DeliveryAddress("Giza", "Dokki Street", 10));
            completedShipment.PrintShipment();

            Console.WriteLine("------------------------------------------");

            // 2) Sealed Method: PriorityInternationalShipment عمل sealed overrideل  GenerateCustomsReport()
            //    فأي كلاس هيورث من PriorityInternationalShipment مش هيقدر يعمل override للميثود دي تاني
            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH005",
                "Medical Equipment",
                6,
                150,
                new DeliveryAddress("Cairo", "Nasr City", 30),
                "France",
                200);
            priorityShipment.GenerateCustomsReport();
            Console.WriteLine("==========================================");
            #endregion

        }
    }
}
