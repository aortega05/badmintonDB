namespace badmintonDB.Domain
{
    public class Country
    {
        private string _idCountry; // (_) used for private variables
        private string _countryName;

        private CountryDAO _couDao; // to manage the access to the database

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
            set { this._couDao = value; }
        }
        
        public Country()
        {
            this._idCountry = "";
            this._countryName = "";
            this._couDao = new CountryDAO(); // an object has to be instantiated
        }

        public Country(string idCou)
        {
            this._idCountry = idCou;
            this._countryName = "";
            this._couDao = new CountryDAO();
        }

        // Methods for matching the persistence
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

            // If code already exists, attempt to generate an alternative one
            if (exists)
            {
                bool codeFound = false;

                // Try all unique combinations from the name
                for (int i = 0; i < _countryName.Length && !codeFound; i++)
                {
                    for (int j = 0; j < _countryName.Length && !codeFound; j++)
                    {
                        for (int k = 0; k < _countryName.Length && !codeFound; k++)
                        {
                            if (i != j && j != k && i != k)
                            {
                                newCode = ("" + _countryName[i] + _countryName[j] + _countryName[k]).ToUpper();

                                // Check if generated code is already used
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
                                    codeFound = true; // found a unique code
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

            _idCountry = newCode; //Asigning the new code that is unique
        }
    }
}

