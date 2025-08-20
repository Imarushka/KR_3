using System.ComponentModel;

namespace KR3
{
    class WAYS
    {
        private string _start, _end, _number;

        public WAYS(string start, string end, string number)
        {
            _start = start;
            _end = end;
            _number = number;
        }
        [DisplayName("Начальный пункт")]//определение имен столбоцов для датагрида
        public string Start //привязки пременных
        {
            get => _start;
            set
            {
                _start = value;
            }
        }
        [DisplayName("Конечный пункт")]
        public string End
        {
            get => _end;
            set
            {
                _end = value;
            }
        }
        [DisplayName("Номер маршрута")]
        public string Number
        {
            get => _number;
            set
            {
                _number = value;
            }
        }
        public override string ToString() => $"Начальный пункт:{this.Start}, Конечный пункт:{this.End}, Номер Маршрута:{this.Number}";
    }
}
