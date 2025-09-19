using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Advertising_platform_chooser.Models
{
    public class Location
    {
        private List<Location> children;
        private string name;
        private string pathName;
        private Location parent;

        //Конструкторы
        public Location(string name, string path)
        {
            this.name = string.Copy(name);
            this.name.Replace("/", "");
            this.name.Replace(":", "");
            this.name.Replace("@", "");
            this.pathName = path.Replace("/", "");
            this.children = null;
            this.parent = null;
        }

        public Location(string name, string path, Location par)
        {
            this.name = string.Copy(name);
            this.pathName = path.Replace("/", "");
            this.children = null;
            this.parent = par;
        }

        //Публичные методы
        public int AddChild(Location child)
        {
            if (this.children == null)
            {
                this.children = new List<Location>(1);
                child.SetParent(this);
                this.children.Add(child);
                return 0;
            }
            else
            {
                bool isUniqueName = true;
                bool isUniquePathName = true;
                for (int i = 0; i < this.children.Count; i++)
                {
                    if (this.children[i].name.Equals(child.name))
                    {
                        isUniqueName = false;
                    }

                    if (this.children[i].pathName.Equals(child.pathName))
                    {
                        isUniquePathName = false;
                    }
                }

                if (isUniqueName && isUniquePathName)
                {
                    child.SetParent(this);
                    this.children.Add(child);
                    return 0;   //метод отработал успешно
                }
                else
                {
                    //проверки на наличие ошибок
                    if (!isUniqueName)
                    {
                        return 1;
                    }

                    if (!isUniquePathName)
                    {
                        return 2;
                    }

                    if (!isUniqueName && !isUniquePathName)
                    {
                        return 3;
                    }
                }
                return 4;       //Прочие ошибки (для упрощения исключяение не выбрасывается)
            }
        }

        public int AddChild(string name, string path)
        {
            Location tmp = new Location(name, path);
            return this.AddChild(tmp);
        }

        /// <returns>Возвращает количество потомков,не учитывает количества потомков у потомков</returns>
        public int GetChildrenCount()
        {
            if (this.children == null)
            {
                return 0;
            }
            else
            {
                return this.children.Count;
            }
        }

        
        /// <returns>Возвращает полное количество локаций, включая себя</returns>
        public int GetLocationFullCount()
        {
            if (this.children == null)
            {
                return 1;
            }
            else
            {
                int sum = 1;
                for (int i = 0; i < this.children.Count; i++)
                {
                    sum = sum + this.children[i].GetLocationFullCount();
                }
                return sum;
            }
        }

        /// Возвращает потомков и потомков у потомков, при совпадении строки
        public Location GetLocationByName(string name)
        {
            if (!name.Equals(this.Name))
            {
                if (this.children == null)
                {
                    return null;
                }
                else
                {
                    for (int i = 0; i < this.children.Count; i++)
                    {
                        if (this.children[i].GetLocationByName(name) != null)
                        {
                            return this.children[i].GetLocationByName(name);
                        }
                    }
                    return null;
                }
            }
            else
            { return this; }
        }

        public Location GetChildByIndex(int index)
        {
            if (this.children == null)
            {
                return null;
            }
            else
            {
                if (index < this.children.Count)
                {
                    for (int i = 0; i < this.children.Count; i++)
                    {
                        if (i==index)
                        {
                            return this.children[i];
                        }
                    }
                }   
                return null;
            }
        }

        public int RemoveChild(Location child)
        {
            if (this.children == null)
            {
                return 1;
            }
            else
            {
                foreach (var item in this.children)
                {
                    if (item == child)
                    {
                        this.children.Remove(item);

                        //очистка списка если список пуст, т.к. все методы написаны с ожиданием того, что в списке есть хотя бы 1 элемент
                        if (this.children.Count==0)
                        {
                            this.children = null;
                        }

                        return 0;
                    }
                }
                return 2;
            }
        }

        public string GetName()
        {
            return this.name;
        }

        public string GetFullName()
        {
            string fullName="";
            if (this.parent!=null)
            {
                fullName = this.parent.GetFullName() + "/";
            }

            fullName = fullName + this.name;

            return fullName;
        }

        public string GetFullPath()
        {
            string fullPath = "";
            if (this.parent != null)
            {
                fullPath = this.parent.GetFullPath();
            }

            fullPath = fullPath +"/"+this.pathName;

            return fullPath;
        }

        public Location GetParent()
        {
            return this.parent;
        }

        public Location GetLocationByPath(string path)
        {
            if (!this.GetFullPath().Equals(path))
            {
                if (this.children != null)
                {
                    for (int i = 0; i < this.children.Count; i++)
                    {
                        if (this.children[i].GetLocationByPath(path) != null)
                        {
                            return this.children[i].GetLocationByPath(path);
                        }
                    }
                    return null;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return this;
            }
        }

        /// Определяет содержится-ли локация среди потомков и потомков у потомков
        public bool IsContains(Location loc)
        {
            if (this.name.Equals(loc.name) && this.GetFullPath().Equals(loc.GetFullPath()))
            {
                return true;
            }

            if (this.children == null)
            {
                return false;
            }
            else
            {
                foreach (var item in this.children)
                {
                    if (item.IsContains(loc))
                    {
                        return true;
                    }
                    if (item==loc)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IsContainsPath(string path)
        {
            if (this.GetFullPath().Equals(path))
            {
                return true;
            }
            else
            {
                if (this.children == null)
                {
                    return false;
                }
                else
                {
                    for (int i = 0; i < this.children.Count; i++)
                    {
                        if (this.children[i].IsContainsPath(path))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        public bool IsContains(string name, string path)
        {
            if (this.name.Equals(name) && this.GetFullPath().Equals(path))
            {
                return true;
            }

            if (this.children == null)
            {
                return false;
            }
            else
            {
                foreach (var item in this.children)
                {
                    if (item.IsContains(name,path))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Пробует добавить в потомков локацию
        /// </summary>
        /// <param name="name"></param>
        /// <param name="path"></param>
        /// <returns>0 - добавлено, 1 - уже содержит, 2 - содержит ошибки в пути, но может быть добавлено, 3 - не возможно добавить</returns>
        public int TryToAddChild(string name, string path)
        {
            int childanswer = 3;
            if (this.children != null)
            {
                for (int i = 0; i < this.children.Count; i++)
                {
                    childanswer = this.children[i].TryToAddChild(name, path);
                    if (childanswer == 0 || childanswer == 1)
                    {
                        return childanswer;
                    }
                }
            }

            if (this.children == null || childanswer > 1)
            {
                int currentpathlength = path.LastIndexOf('/');
                //Нужно решить вопрос с длинами строк, т.к. на Москве всё крашиться
                string paramPathSubstring = path.Substring(0, path.LastIndexOf('/'));//отсечённая часть от path, которая должна содержать path к текущей локации, без последней части

                if (paramPathSubstring.Equals(this.GetFullPath()))
                {
                    if (this.IsContains(name, path))
                    {
                        return 1;
                    }
                    else
                    {
                        //Если значение GetFullPath текущей локации равно отсечённому значению, сл-но добавляемая локация может стать потомком
                        string endpath = path.Substring(currentpathlength);
                        if (this.children == null)
                        {
                            this.children = new List<Location>(1);
                        }
                        this.AddChild(name, endpath);
                        return 0;
                    }
                }
            }
            return 3;
        }

        //Приватные методы
        private void SetParent(Location par)
        {
            if (this.parent!=null)
            {
                this.parent.RemoveChild(this);
            }
            this.parent = par;
        }


        //Свойства
        public string Name
        {
            get { return this.name; }
            set 
            {
                this.name = string.Copy(value);
                this.name.Replace("/", "");
                this.name.Replace(":", "");
                this.name.Replace("@", "");
            }
        }

        public string PathName
        {
            get { return this.pathName; }
            set
            {
                this.pathName = value;
                this.pathName.Replace("/", "");
            }
        }



    }
}