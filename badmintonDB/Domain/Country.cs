using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace badmintonDB.Domain
{
    public class Country
    {
        private string _idCountry; //(_) used for private variables
        private string _countryName;

        private CountryDAO _couDao;

        public string idCountry
        {
            get { return this._idCountry; }
            set { this._idCountry = value; }
        }

        public string countryName
        {
            get { return this._countryName; }
            set { this._countryName = value; }
        }

        public CountryDAO couDAO
        {
            get { return this._couDao; }
            set { this.couDAO = value; }
        }

        public Country()
        {
            this._idCountry = "";
            this._countryName = "";
            this._couDao = new CountryDAO(); //an object has to be instantiated
        }
        public Country(string idCou)
        {
            this._idCountry = idCou;
            this._countryName = "";
            this._couDao = new CountryDAO();
        }
        //methods for matching the persistence
        public List<Country> ReadAllCountries()
        {
            return this.couDAO.ReadAll();
        }

        public void ReadCountryById()
        {
            this.couDAO.ReadById(this);
        }

        public void ReadCountryByName()
        {
            this.couDAO.ReadByName(this);
        }

        public int InsertCountry()
        {
            return this.couDAO.Insert(this);
        }

        public int UpdateCountry()
        {
            return this.couDAO.Update(this);
        }

        public int DeleteCountry()
        {
            return this.couDAO.Delete(this);
        }
        public void GenerateCountryCode()
        {
            if (string.IsNullOrEmpty(_countryName) || _countryName.Length < 3)
            {
                throw new ArgumentException("Country name has to have at least 3 characters.");
            }

            string baseCode = _countryName.Substring(0, 3).ToUpper();
            string newCode = baseCode;

            List<Country> allCountries = _couDao.ReadAll();

            // Verifies if the code already exists
            bool exists = false;
            foreach (Country country in allCountries)
            {
                if (country.idCountry == newCode)
                {
                    exists = true;
                    break;
                }
            }

            // if it exists, it generated a new one
            if (exists)
            {
                bool codeFound = false;
                for (int i = 0; i < _countryName.Length && !codeFound; i++)
                {
                    for (int j = 0; j < _countryName.Length && !codeFound; j++)
                    {
                        for (int k = 0; k < _countryName.Length && !codeFound; k++)
                        {
                            if (i != j && j != k && i != k)
                            {
                                newCode = ("" + _countryName[i] + _countryName[j] + _countryName[k]).ToUpper();

                                // Verify if the new one is in the list
                                exists = false;
                                foreach (var country in allCountries)
                                {
                                    if (country.idCountry == newCode)
                                    {
                                        exists = true;
                                        break;
                                    }
                                }

                                if (!exists)
                                {
                                    codeFound = true;
                                    break;
                                }
                            }
                        }
                    }
                }

                if (!codeFound)
                {
                    throw new InvalidOperationException("Not possible to generate a country code for your country.");
                }
            }

            // Assing the new code to the country
            _idCountry = newCode;
        }





    }
}

