using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Advertising_platform_chooser.Models
{
    public class DataBank
    {
        public Location location;
        public List<Platform> platforms;
        public string choosenLocation;
        public List<Platform> choosenPlatforms;

        public void MatchPlatforms()
        {
            if (choosenLocation != null)
            {
                if (this.location != null && this.platforms != null && this.platforms.Count > 0) //проверка заполненности необходимых полей для поиска
                {
                    //Очистка списка перед началом поиска
                    ClearChoosenPlatforms();

                    //Получение локации по имени (работает рекурсивно, поэтому даст потомков, если будут соответсвовать параметру)
                    Location tmp = this.location.GetLocationByName(choosenLocation);
                    if (tmp != null)
                    {
                        string path = tmp.GetFullPath();    //т.к. в Платформах локации хранятся в виде путей, берётся полный путь из нужной локации
                        for (int i = 0; i < platforms.Count; i++)
                        {
                            for (int j = 0; j < platforms[i].GetLocationCount(); j++) //Перебор локации в платформе
                            {
                                string tmploaction = platforms[i].GetLocationByIndex(j); //Получение локации из платформы
                                if (tmploaction != null)
                                {
                                    //Т.к. path - содержит полный путь до локации,
                                    //а tmploaction может содержать путь до менее вложенных элементов, действие которых распространяется на нужную локацию,
                                    //производится поиск подстроки tmploaction в path
                                    if (path.IndexOf(tmploaction) != -1)
                                    {
                                        if (this.choosenPlatforms == null)// проверка на первое добавление, чтобы не добавлять в null
                                        {
                                            this.choosenPlatforms = new List<Platform>(1);
                                        }
                                        this.choosenPlatforms.Add(platforms[i]);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    //Очистка списка если поиск был не удачным
                    ClearChoosenPlatforms();
                }
            }
        }

        private void ClearChoosenPlatforms()
        {
            if (this.choosenPlatforms != null)
            {
                this.choosenPlatforms = null;
            }
        }
    }
}