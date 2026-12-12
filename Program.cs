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
        }
    }
}
