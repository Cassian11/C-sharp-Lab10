using Domain;
using Interfaces;
using Optymalizacja;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication
{
    public class PiesViewModel : ViewModelBase
    {
        private IPiesRepository _repository;
        private Pies _piesEntity = null;
        private string _wynikMonteCarlo;

        // Komendy
        private ICommand _deleteCommand;
        private ICommand _editCommand;
        private ICommand _saveCommand;
        private ICommand _resetCommand;
        private ICommand _funkcja1Command;
        private ICommand _funkcja2Command;

        public PiesRecord PiesRecord { get; set; }

        public PiesViewModel(IPiesRepository repository)
        {
            _piesEntity = new Pies();
            _repository = repository;
            PiesRecord = new PiesRecord();
            GetAll();
        }

        public string WynikMonteCarlo
        {
            get => _wynikMonteCarlo;
            set
            {
                _wynikMonteCarlo = value;
                OnPropertyChanged("WynikMonteCarlo");
            }
        }

        // --- OBSŁUGA REPOZYTORIUM ---

        public async Task GetAll()
        {
            try
            {
                var data = await _repository.GetAll();
                PiesRecord.PsyRecords = new ObservableCollection<PiesRecord>(
                    data.Select(p => new PiesRecord
                    {
                        PiesID = p.PiesID,
                        Imie = p.Imie,
                        Waga = p.Waga
                    })
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas pobierania danych: " + ex.Message);
            }
        }

        public ICommand DeleteCommand => _deleteCommand ??= new RelayCommand(param => DeletePies((int)param), null);

        public void DeletePies(int id)
        {
            if (MessageBox.Show("Czy na pewno chcesz usunac ten rekord?", "Schronisko", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _repository.Delete(id);
                    MessageBox.Show("Rekord zostal pomyslnie usuniety");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd podczas usuwania" + ex.InnerException);
                }
                finally
                {
                    GetAll();
                }
            }
        }

        public ICommand EditCommand => _editCommand ??= new RelayCommand(param => _ = EditPies((int)param), null);

        public async Task EditPies(int id)
        {
            try
            {
                var model = await _repository.GetByID(id);
                if (model != null)
                {
                    PiesRecord.PiesID = model.PiesID;
                    PiesRecord.Imie = model.Imie;
                    PiesRecord.Waga = model.Waga;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas edycji: " + ex.Message);
            }
        }

        public ICommand SaveCommand => _saveCommand ??= new RelayCommand(param => SaveData(), null);

        public void SaveData()
        {
            if (PiesRecord != null)
            {
                _piesEntity.PiesID = PiesRecord.PiesID;
                _piesEntity.Imie = PiesRecord.Imie;
                _piesEntity.Waga = PiesRecord.Waga;

                try
                {
                    if (PiesRecord.PiesID <= 0)
                    {
                        _repository.Add(_piesEntity);
                        MessageBox.Show("Nowy rekord zostal pomyslnie zapisany");
                    }
                    else
                    {
                        _repository.Update(_piesEntity);
                        MessageBox.Show("Rekord zostal pomyslnie zaktualizowany");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd podczas zapisywania" + ex.InnerException);
                }
                finally
                {
                    GetAll();
                    ResetData();
                }
            }
        }

        public ICommand ResetCommand => _resetCommand ??= new RelayCommand(param => ResetData(), null);

        public void ResetData()
        {
            PiesRecord.PiesID = 0;
            PiesRecord.Imie = string.Empty;
            PiesRecord.Waga = 0;
        }

        // --- ZADANIE A: MONTE CARLO ---

        public ICommand Funkcja1Command => _funkcja1Command ??= new RelayCommand(async param => await ObslugaFunkcja1());
        public ICommand Funkcja2Command => _funkcja2Command ??= new RelayCommand(async param => await ObslugaFunkcja2());

        public async Task ObslugaFunkcja1()
        {
            WynikMonteCarlo = "Obliczanie Funkcji Rosenbrocka...";

            // Definicja lokalna zgodnie z treścią zadania
            Func<double, double, double> rosenbrock = (x, y) =>
                Math.Pow(1 - x, 2) + 100 * Math.Pow(y - Math.Pow(x, 2), 2);

            var wynik = await MonteCarlo.ZnajdzMinimumFunkcji2D_Parallel(-5, 5, -5, 5, 1000000000, rosenbrock);

            WynikMonteCarlo = $"Rosenbrock -> X: {wynik.x:F4}, Y: {wynik.y:F4}, F(x,y): {wynik.fVal:F4}";
        }

        public async Task ObslugaFunkcja2()
        {
            WynikMonteCarlo = "Obliczanie Funkcji 2 (Lambda)...";

            // Przekazanie jako wyrażenie lambda zgodnie z treścią zadania
            var wynik = await MonteCarlo.ZnajdzMinimumFunkcji2D_Parallel(-10, 10, -10, 10, 1000000000,
                (x, y) => Math.Pow(x - 4, 2) + Math.Pow(y + 2, 2));

            WynikMonteCarlo = $"Funkcja 2 -> X: {wynik.x:F4}, Y: {wynik.y:F4}, F(x,y): {wynik.fVal:F4}";
        }
    }
}