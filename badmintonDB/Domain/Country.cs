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
            string baseCode = this._countryName.Substring(0, 3).ToUpper();
            string newCode = baseCode;
            int suffix = 1;

            while (this._couDao.ReadAll().Any(c => c.idCountry == newCode))  // If the code already exists
            {
                string prefix = baseCode.Substring(0, 2);
                char nextLetter = this._countryName[2 + suffix];
                newCode = prefix + nextLetter.ToString().ToUpper();
                suffix++;
            }
            this._idCountry = newCode;
        }
    }
}

