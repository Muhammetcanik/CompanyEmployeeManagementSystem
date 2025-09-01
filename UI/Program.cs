using ManagementSystemApp.Repo2.UnitOfWorks;
using ManagementSystemApp.Service2.Concretes;
using ManagementSystemApp.Service2.Interfaces;
using Microsoft.EntityFrameworkCore;
using StockApp.Repo2.Contexts;

namespace PersonelManagementApp.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();
            UnitOfWork unitOfWork = new UnitOfWork(context);
            IDepartment departmentService = new DepartmentService(unitOfWork);
            IEmployee employeeService = new EmployeeService(unitOfWork);
            IPosition positionService = new PositionService(unitOfWork);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- ÇALIŞAN TAKİP SİSTEMİ ---");
                
                Console.WriteLine("0. Uygulamadan Çıkış");
                Console.WriteLine("1. Departmanları Listele");
                Console.WriteLine("2. Departman Ekle");
                Console.WriteLine("3. Departman Sil");
                Console.WriteLine("4. Elemanları Listele");
                Console.WriteLine("5. Eleman Ekle");
                Console.WriteLine("6. Eleman Sil");
                Console.WriteLine("7. Pozisyonları Listele");
                Console.WriteLine("8. Pozisyon Ekle");
                Console.WriteLine("9. Pozisyon Sil");

                string input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        
                        case "0":
                            Console.WriteLine("Uygulama kapandı");
                            exit = true;
                            break;
                            
                        case"1":
                            Console.WriteLine("\nDepartmanları Listele\n ");
                            foreach (var item in departmentService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Name : {item.Name} Code : {item.Code}");
                            }
                            break;
                        case "2":
                            Console.WriteLine("\nDepartman Ekle\n");
                            Console.WriteLine("Ekleme yapacağınız departman ismini giriniz :");
                            string name = Console.ReadLine();
                            Console.WriteLine("Departman Codu giriniz :");
                            string code = Console.ReadLine();
                            departmentService.Add(name, code);
                            break;
                            case "3":
                            foreach (var item in departmentService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Name : {item.Name} Code : {item.Code}");
                            }
                            Console.WriteLine("\nDepartman Silme\n");
                            Console.WriteLine("Silmek istediğiniz departmanın Id'sini giriniz :");
                            int id = int.Parse(Console.ReadLine()); 
                            departmentService.Delete(id);
                            Console.WriteLine("Departman başarılı bir şekilde silindi.");
                            break;
                        case "4":
                            Console.WriteLine( "\nElemanları Listele :\n" );
                            foreach (var item in employeeService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Name: {item.FirstName} LastName : {item.LastName} Tc:{item.Tc} Email : {item.Email}");
                            }

                            break;
                        case "5":
                            Console.WriteLine("\nEleman Ekle\n");

                            Console.WriteLine("Yeni eleman ismini giriniz :");
                            string firstName = Console.ReadLine();
                            Console.WriteLine(" Yeni eleman soyismini giriniz :");
                            string lastName = Console.ReadLine();
                            Console.WriteLine("Eleman Tc'sini Giriniz :");
                            string tc = Console.ReadLine();
                            Console.WriteLine("Eleman Email'ini Giriniz :");
                            string email = Console.ReadLine();
                            Console.WriteLine("Eleman Maaşını Giriniz:");
                            decimal salary = decimal.Parse(Console.ReadLine());
                            Console.WriteLine("Eleman Departman Id'sini Giriniz :");
                            int depatId = int.Parse(Console.ReadLine());

                            Console.WriteLine("Eleman Pozisyon Id'sini Giriniz :");
                            int posId = int.Parse(Console.ReadLine());
                            Console.WriteLine("Giriş Tarihi");
                            DateTime h = DateTime.Parse(Console.ReadLine());
                            Console.WriteLine("Telefon numarası:");
                            string phone = Console.ReadLine();

                            employeeService.Add(firstName, lastName, tc, email,salary,depatId,posId,h,phone);
                            Console.WriteLine("Yeni Çalışan Başarılı Bir Şekilde Eklendi");
                            break;
                            case "6":
                            Console.WriteLine("\nEleman Silme\n");
                            foreach (var item in employeeService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Name: {item.FirstName} LastName : {item.LastName} Tc:{item.Tc} Email : {item.Email}");
                            }

                            Console.WriteLine("Silmek istediğiniz eleman Id'sini giriniz :");
                            int employeeId = int.Parse(Console.ReadLine());
                            employeeService.Delete(employeeId);
                            Console.WriteLine("Eleman Başarılı Bir Şekilde Silindi.");
                            break;
                        case "7":
                            Console.WriteLine("Pozisyonları Listele:");
                            foreach (var item in positionService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Title : {item.Title} Min Maaş :{item.MinSalary} Maks Maaş : {item.MaxSalary}");
                            }
                            break;

                        case "8":
                            Console.WriteLine("Pozisyon Ekle");
                            
                            Console.WriteLine("Pozisyon ismini giriniz :");
                            string title = Console.ReadLine();
                            Console.WriteLine("Min Maaşı Giriniz :");
                            decimal minsalary = decimal.Parse(Console.ReadLine());
                            Console.WriteLine("Maks Maaşı Giriniz :");
                            decimal maxsalary = decimal.Parse(Console.ReadLine());
                           
                            positionService.Add(title, minsalary, maxsalary);
                            Console.WriteLine("Pozisyon Başarılı Bir Şekilde Eklendi.");

                            break;

                        default:
                            Console.WriteLine("Hatalı Tuşlama Yaptınız 1-8 arasında bir tuşlama yapınız.");
                            break;
                        case "9":
                            Console.WriteLine("Pozisyon Kaldır");
                            foreach (var item in positionService.GetAllActive())
                            {
                                Console.WriteLine($" Id : {item.Id} Title : {item.Title} Min Maaş :{item.MinSalary} Maks Maaş : {item.MaxSalary}");
                            }

                            Console.WriteLine("Silmek istediğiniz Id seçiniz.");
                            int posid = int.Parse(Console.ReadLine());
                            positionService.Delete(posid);

                            Console.WriteLine("Pozisyon Başarılı Bir Şekilde Silindi");
                            break;
                    }

                }
                catch (Exception ex)
                {

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }


            }
        }
}
