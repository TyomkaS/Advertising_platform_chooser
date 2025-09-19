using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Text;
using Advertising_platform_chooser.Models;

/*
 * Это мой первый проект на MVC, до этого был в разработке проект на Windows Forms  для работы с SQL.
 * Поэтому пришлось быстро искать недостающие знания по MVC, однако получить сразу всю необходимую информацию не получилось,
 * Поэтому модели не спроектированны для прямой конвертации под базы данных.
 * А также использовано статическое поле DataBank, чтобы приложение могло работать без использования баз данных.
 * К сожалению, информацию, о желательном использовании баз данных, я узнал силишком поздно, чтобы иметь возможность изменить проект и уложиться в сроки.
 * 
 * 
 * Проект разработан в Visual Studio 2019
 */

namespace Advertising_platform_chooser.Controllers
{
    public class HomeController : Controller
    {
        private static DataBank bank;
        //private static Location location;

        public HomeController()
            //Конструктор нужен для инициализации значений по умолчнию
        {
            if (bank==null)
            {
                bank = new DataBank();
                if (bank.location==null)
                {
                    bank.location = new Location("Россия", "ru");
                    bank.location.AddChild("Свердловская область", "svrd");
                    bank.location.AddChild("Пермская область", "permobl");
                    bank.location.AddChild("Челябинская область", "chelobl");
                    bank.location.AddChild("Москва", "msk");
                    Location tmp = bank.location.GetLocationByName("Свердловская область");
                    tmp.AddChild("Екатеринбург", "ekb");
                    tmp.AddChild("Ревда", "revda");
                    tmp.AddChild("Первоуральск", "pervik");
                }

                if (bank.platforms==null)
                {
                    bank.platforms = new List<Platform>(4);
                    Platform tmp = new Platform("Яндекс.Директ");
                    tmp.AddLocation(bank.location);
                    bank.platforms.Add(tmp);

                    tmp = new Platform("Ревдинский рабочий");
                    Location temp = bank.location.GetLocationByPath("/ru/svrd/revda");
                    tmp.AddLocation(temp);
                    temp = bank.location.GetLocationByPath("/ru/svrd/pervik");
                    tmp.AddLocation(temp);
                    bank.platforms.Add(tmp);


                    tmp = new Platform("Газета уральских москвичей");
                    temp = bank.location.GetLocationByPath("/ru/msk");
                    tmp.AddLocation(temp);
                    temp = bank.location.GetLocationByPath("/ru/permobl");
                    tmp.AddLocation(temp);
                    temp = bank.location.GetLocationByPath("/ru/chelobl");
                    tmp.AddLocation(temp);
                    bank.platforms.Add(tmp);

                    tmp = new Platform("Крутая реклама");
                    temp = bank.location.GetLocationByPath("/ru/svrd");
                    tmp.AddLocation(temp);
                    bank.platforms.Add(tmp);
                }
            }
            
            
            
        }
        public ActionResult Index()
        {
            return View(bank);
        }

        [HttpPost]
        public ActionResult Index(string selectedValue)
        {
            if (selectedValue!=null)
            {
                bank.choosenLocation = selectedValue;
                bank.MatchPlatforms();
            }
            return View(bank);
        }

        public ActionResult Platform()
        {
            ViewBag.Message = "Включён стандартный список площадок";

            return View(bank);
        }

        [HttpPost]
        public ActionResult Platform(HttpPostedFileBase fileUpload)
        {
            string viewbagmessage = "";
            if (fileUpload != null && fileUpload.ContentLength > 0)
            {
                // Получение имени файла
                string fileName = Path.GetFileName(fileUpload.FileName);
                // Определение пути для сохранения файла
                string filePath = Path.Combine(Server.MapPath("~/App_Data/Uploads"), fileName); // Нужно создайть папку App_Data/Uploads в корне проекта

                // Сохранение файла
                fileUpload.SaveAs(filePath);
                List<string> uploadedStrings = new List<string>();

                if (UploadFileReader(filePath, uploadedStrings) == 0)
                {
                    //Блок проверки данных
                    int beforePlatformCorrectUpoloadedStringFilter = uploadedStrings.Count();
                    CorrectUpoloadedStringFilter(uploadedStrings, 2);//Проверка корректности заполнения строк, с удалением некорректных
                    int afterPlatformCorrectUpoloadedStringFilter = uploadedStrings.Count();
                    if (afterPlatformCorrectUpoloadedStringFilter == 0)
                    {
                        viewbagmessage = "Вы ввели не корректные данные.";
                    }
                    else
                    {
                        if (afterPlatformCorrectUpoloadedStringFilter != beforePlatformCorrectUpoloadedStringFilter)
                        {
                            viewbagmessage = "Не все указанные платформы были введены коректно.";
                        }

                        List<Platform> tmp = UpdatePlatformList(uploadedStrings);
                        if (tmp!=null)
                        {
                            bank.platforms = tmp;
                            viewbagmessage += "Данные загружены.";
                        }
                        else
                        {
                            viewbagmessage = "Не удалось загрузить данные.";
                        }
                    }

                }
                else
                {
                    viewbagmessage = "Не удалось считать данные.";
                }
            }
            else
            {
                viewbagmessage = "Файл не загружен.";
            }

            ViewBag.Message = viewbagmessage;

            return View(bank);
        }

        private bool IsCorrectPlatformUploadedString(string upoladedlocation)
        {

            if (upoladedlocation.IndexOf(':') != -1 && upoladedlocation.IndexOf(':') != 0) //если строка не содержит символа ":", или он в начале строки
            {
                string pathpart = upoladedlocation.Substring(upoladedlocation.IndexOf(':') + 1);
                string namepart = upoladedlocation.Substring(0, upoladedlocation.IndexOf(':'));
                if (namepart.IndexOf(':') == -1 && namepart.IndexOf('@') == -1 && namepart.IndexOf('/') == -1)
                {
                    if (pathpart.IndexOf(':') == -1 && pathpart.IndexOf(":,/") == -1)
                    {
                        if (pathpart.IndexOf('/') != -1 && upoladedlocation.IndexOf('/') >= 2) //если строка не содержит символа "/", или он раньше, чем 1 символ
                                                                                               //минимум 2 первых символа отведены на текстовое название по типу "Р:/ru"
                        {
                            if (pathpart.IndexOf("//") == -1)//если строка не содержит сочетание символов
                            {
                                return true;
                            }
                        }
                    }
                }

            }
            return false;
        }

        private List<Platform> UpdatePlatformList(List<string> uploadedStrings)
        {
            List<Platform> platforms = null;

            if (uploadedStrings != null && uploadedStrings.Count > 0)
            {
                platforms = new List<Platform>(uploadedStrings.Count);
                for (int i = 0; i < uploadedStrings.Count; i++)
                {
                    //ожидает проверенных строк, поэтому дополнительных проверок на правильность заполнения строк здесь не проводится
                    string name = uploadedStrings[i].Substring(0, uploadedStrings[i].IndexOf(':'));
                    string paths = uploadedStrings[i].Substring(uploadedStrings[i].IndexOf(':')+1);

                    //проверка paths на количество локаций, отделённых символами ','
                    int locationCount = paths.Count(c => c == ',');//Linq

                    //инициализация локаций
                    List<string> locations = null;
                    if (locationCount == 0)
                    {
                        locations = new List<string>(1);
                        locations.Add(paths);
                    }
                    else
                    {
                        locations = new List<string>(locationCount);
                        int end;
                        for (int j = 0; j < locationCount; j++)
                        {
                            end = paths.IndexOf(',');
                            if (j == locationCount - 1)//если последняя итерация, остаток строки равен пути локации
                            {
                                locations.Add(paths);
                            }
                            else
                            {
                                locations.Add(paths.Substring(0, end));
                                paths = paths.Substring(end);//отсечение обработанной части
                            }
                        }
                    }

                    Platform platform = new Platform(name);
                    platforms.Add(platform);

                    if (locationCount == 0)
                    {
                        platforms[i].AddLocation(bank.location.GetLocationByPath(locations[0]));
                    }
                    else
                    {
                        for (int j = 0; j < locationCount; j++)
                        {
                            platforms[i].AddLocation(bank.location.GetLocationByPath(locations[j]));
                            //даже если вернётся null, в методе AddLocation этот варинат предусмотрен
                        }
                    }
                    
                }
            }

            return platforms;
        }
        public ActionResult Location()
        {
            ViewBag.Message = "Включён стандартный список локаций";

            return View(bank.location);
        }

        [HttpPost]
        public ActionResult Location(HttpPostedFileBase fileUpload)
        {
            string viewbagmessage="";
            if (fileUpload != null && fileUpload.ContentLength > 0)
            {
                // Получение имени файла
                string fileName = Path.GetFileName(fileUpload.FileName);
                // Определение пути для сохранения файла
                string filePath = Path.Combine(Server.MapPath("~/App_Data/Uploads"), fileName); // Нужно создайть папку App_Data/Uploads в корне проекта

                // Сохранение файла
                fileUpload.SaveAs(filePath);
                List<string> uploadedStrings = new List<string>();

                if (UploadFileReader(filePath, uploadedStrings)==0)
                {
                    //Блок проверки данных
                    int beforeLocationCorrectUpoloadedStringFilter = uploadedStrings.Count();
                    CorrectUpoloadedStringFilter(uploadedStrings,1);//Проверка корректности заполнения строк, с удалением некорректных
                    int afterLocationCorrectUpoloadedStringFilter = uploadedStrings.Count();
                    if (afterLocationCorrectUpoloadedStringFilter == 0)
                    {
                        viewbagmessage = "Вы ввели не корректные данные.";
                    }
                    else
                    {
                        if (afterLocationCorrectUpoloadedStringFilter!= beforeLocationCorrectUpoloadedStringFilter)
                        {
                            viewbagmessage = "Не все указанные локации были введены коректно.";
                        }

                        Location tmp = LocationIerarchyBuilder(uploadedStrings);
                        if (tmp != null)
                        {
                            bank.location = tmp;
                            viewbagmessage += "Данные загружены.";
                        }
                        else
                        {
                            viewbagmessage = "Не удалось загрузить данные.";
                        }
                    }

                }
                else
                {
                    viewbagmessage = "Не удалось считать данные.";
                }
            }
            else
            {
                viewbagmessage = "Файл не загружен.";
            }

            ViewBag.Message = viewbagmessage;

            return View(bank.location);
        }

        private int UploadFileReader (string filePath, List<string> uploadedStrings)
        {
            
            using (System.IO.StreamReader reader = new System.IO.StreamReader(filePath, Encoding.GetEncoding(1251)))
            {
                while (!reader.EndOfStream)
                {
                    uploadedStrings.Add(reader.ReadLine());
                }
            }

            if (uploadedStrings.Count != 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        private delegate bool IsCorrectUploadedString(string str); //нужен для метода CorrectUpoloadedStringFilter
        private void CorrectUpoloadedStringFilter(List<string> uploadedStrings, int algorithmindex)
        {
            IsCorrectUploadedString corrector;
            switch (algorithmindex)
            //так сделано для возможности расширения возможных проверок списка загруженных строк.
            //здесь используется делегат IsCorrectUploadedString, принимающий строку,
            //в блоках case итератору присваивается нужный метод, возращающий bool, и принмающий в качестве параметра строку,
            //далее, в методе UpoloadedStringFilter при проверке вызывается нужный метод, переданный в качестве параметра corrector
            {
                case 1:
                    corrector = IsCorrectLocationUploadedString;
                    UpoloadedStringFilter(uploadedStrings, corrector);
                    break;
                case 2:
                    corrector = IsCorrectPlatformUploadedString;
                    UpoloadedStringFilter(uploadedStrings, corrector);
                    break;
                default:
                    break;
            }         
        }

        private void UpoloadedStringFilter(List<string> uploadedStrings, IsCorrectUploadedString corrector)
        {
            int iterator = 0;

            while (iterator < uploadedStrings.Count)
            {
                if (!corrector(uploadedStrings[iterator]))
                {
                    uploadedStrings.RemoveAt(iterator);
                }
                else
                {
                    iterator++;
                }
            }
        }

        private bool IsCorrectLocationUploadedString(string upoladedlocation)
        {
            //переменные в комнетариях использовались для тестов
            //bool firstCondition = (upoladedlocation.IndexOf(':') != -1);
            //bool secondCondition = (upoladedlocation.IndexOf(':') != 0);
            //bool summarycondition = (firstCondition || secondCondition);
            if (upoladedlocation.IndexOf(':') != -1 && upoladedlocation.IndexOf(':') != 0) //если строка не содержит символа ":", или он в начале строки
            {
                string pathpart = upoladedlocation.Substring(upoladedlocation.IndexOf(':')+1);
                string namepart = upoladedlocation.Substring(0,upoladedlocation.IndexOf(':'));
                if (namepart.IndexOf(':')==-1 && namepart.IndexOf('@') == -1 && namepart.IndexOf('/') == -1)
                {
                    if (pathpart.IndexOf(':') == -1)
                    {
                        if (pathpart.IndexOf('/') != -1 && upoladedlocation.IndexOf('/') >= 2) //если строка не содержит символа "/", или он раньше, чем 2 символ
                                                                                               //минимум 2 первых символа отведены на текстовое название по типу "Р:/ru"
                        {
                            if (pathpart.IndexOf("//") == -1)//если строка не содержит сочетание символов
                            {
                                return true;
                            }
                        }
                    }
                }
                 
            }
            return false;
        }

        private Location LocationIerarchyBuilder(List<string> uploadedStrings)
        {
            List<Location> list = new List<Location>(1);

            int maximalslachcount = 0;
            //Определяется самое большое количество вхождений / в строки
            //Для определения количества проходов по циклку со списком строк, для построения списка локаций с иерархией
            for (int i = 0; i < uploadedStrings.Count; i++)
            {
                int count = uploadedStrings[i].Count(c => c == '/');//Linq
                if (count> maximalslachcount)
                {
                    maximalslachcount = count;
                }
            }

            //Ужасный блок кода, но ни чего лучше не придумал
            //Алгоритм действия
            //Берётся элемент из списка, отбирается та часть, содержащая путь локации (т.е. иерархию)
            //Проверяется на количество вхождений символа "/"
            //Если количество равно итератору i, т.о. достигается проверка элементов с одинаковым уровнем вложенности
            //тогда проверяется можно-ли добавить в ранее добалвенные элементы
            int protectionExitIterator = 0;
            while (uploadedStrings.Count!=0 || protectionExitIterator >= 20)
            {
                for (int i = 1; i < maximalslachcount+1; i++)
                {
                    for (int j = 0; j < uploadedStrings.Count; j++)
                    {
                        string tmpstr = uploadedStrings[j]; //для тестов
                        int devider = uploadedStrings[j].IndexOf(':');
                        string pathpart = uploadedStrings[j].Substring(devider+1);
                        if (pathpart.Count(c => c == '/')==i)//Linq
                        {
                            if (list.Count > 0)
                            {
                                string  namepart = uploadedStrings[j].Substring(0,devider);
                                for (int k = 0; k < list.Count; k++)
                                {

                                    switch (list[k].TryToAddChild(namepart,pathpart))
                                    {
                                        case 0:
                                            uploadedStrings.RemoveAt(j);
                                            j--;
                                            break;
                                        case 1:
                                            uploadedStrings.RemoveAt(j);
                                            j--;
                                            break;
                                        default:
                                            break;
                                    }
                                }


                            }
                            else
                            {
                                //Добавляется первый элемент
                                string namepart = uploadedStrings[j].Substring(0,devider);
                                Location tmp = new Location(namepart, pathpart);
                                list.Add(tmp);
                                uploadedStrings.RemoveAt(j);
                                j--; //убавляется на еденицу, т.к. следующий за удалённым элементом элемнт стал с его индексом, и при следующей итерации его нужно проверить
                            }
                        }
                    }
                }
                protectionExitIterator++;
            }

            if (list.Count > 0)
            {
                int maximalLocationCount = 0;
                int iterator = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].GetLocationFullCount()> maximalLocationCount)
                    {
                        maximalLocationCount = list[i].GetLocationFullCount();
                        iterator = i;
                    }
                }
                //Возвращается наиболее полная база с локациями
                return list[iterator];

            }
            else
            {
                return null;
            }    
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}