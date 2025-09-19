using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Advertising_platform_chooser.Models
{
    public class Platform
    {
        private string name;

        private List<string> locations;

        public Platform(string name)
        {
            this.name = name;
            this.name.Replace("/", "");
            this.name.Replace(":", "");
            this.name.Replace("@", "");
            this.locations = null;
        }

        public string Name
        { 
            get { return this.name;}
            set
            {
                this.name = value;
                this.name.Replace("/", "");
                this.name.Replace(":", "");
                this.name.Replace("@", "");
            }
        }

        public bool AddLocation(Location loc)
        {
            if (loc!=null)
            {
                if (this.locations == null)
                {
                    this.locations = new List<string>(1);
                    this.locations.Add(loc.GetFullPath());
                    return true;
                }
                else
                {
                    for (int i = 0; i < this.locations.Count; i++)
                    {
                        if (this.locations[i] == loc.GetFullPath())
                        {
                            return false;
                        }
                    }
                    this.locations.Add(loc.GetFullPath());
                    return true;
                }
            }
            return false;
            
        }

        public bool RemoveLocation(Location loc)
        {
            if (this.locations == null)
            {
                return false;
            }
            else
            {
                for (int i = 0; i < this.locations.Count; i++)
                {
                    //Метод Remove не используется, т.к. Equals не написан
                    if (this.locations[i] == loc.GetFullPath())
                    {
                        this.locations.RemoveAt(i);
                        return true;                        
                    }
                }
                return false;
            }
        }

        public bool RemoveLocationAt(int index)
        {
            if (this.locations == null)
            {
                return false;
            }
            else
            {
                if (index > this.locations.Count - 1)
                {
                    return false;
                }
                else
                {
                    this.locations.RemoveAt(index);
                    if (this.locations.Count==0)
                    {
                        this.locations = null;
                    }
                    return true;
                }
            }
        }

        public int GetLocationCount()
        {
            if (this.locations!=null)
            {
                return this.locations.Count;
            }
            return 0;

        }


        public string GetLocationByIndex(int index)
        {
            if (this.locations == null)
            {
                return null;
            }
            else
            {
                if (index > this.locations.Count - 1)
                {
                    return null;
                }
                else
                {
                    return this.locations[index];
                }
            }
        }

        public void UploadPlatforms(List<string> uploadedstrings)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">Принимает полный путь</param>
        /// <returns></returns>
        public string GetLocationByPath(string path)
        {
            if (this.locations == null)
            {
                return null;
            }
            else
            {
                for (int i = 0; i < this.locations.Count; i++)
                {
                    if (this.locations[i].Equals(path))
                    {
                        return this.locations[i];
                    }
                }
                return null;
            }
        }

    }
}