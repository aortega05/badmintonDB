using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace badmintonDB.Domain
{
    public class Season
    {
        private int _idSeason;
        private string _seasonName;
        private List<Edition> _editions;

        public int IdSeason
        {
            get { return _idSeason; }
            set { _idSeason = value; }
        }

        public string SeasonName
        {
            get { return _seasonName; }
            set { _seasonName = value; }
        }

        public List<Edition> Editions
        {
            get { return _editions; }
            set { _editions = value; }
        }

        public Season()
        {
            _editions = new List<Edition>();
        }

        public Season(int id, string name)
        {
            _idSeason = id;
            _seasonName = name;
            _editions = new List<Edition>();
        }

        public void AddEdition(Edition edition)
        {
            _editions.Add(edition);
        }

        public void RemoveEdition(Edition edition)
        {
            _editions.Remove(edition);
        }

        // Métodos para interactuar con la capa de persistencia (asumiendo que existen)
        public List<Season> ReadAllSeasons()
        {
            // Implementar lógica para leer todas las temporadas
            return new List<Season>();
        }

        public void ReadSeasonById(int id)
        {
            // Implementar lógica para leer una temporada por ID
        }

        public int InsertSeason()
        {
            // Implementar lógica para insertar una temporada
            return 1; // Retornar 1 si la inserción fue exitosa
        }

        public int UpdateSeason()
        {
            // Implementar lógica para actualizar una temporada
            return 1; // Retornar 1 si la actualización fue exitosa
        }

        public int DeleteSeason()
        {
            // Implementar lógica para eliminar una temporada
            return 1; // Retornar 1 si la eliminación fue exitosa
        }

        public Season(int id)
        {
            this._idSeason = id;
            this._seasonName = "";
           this._editions= new List<Edition>();
        }
    }
}

