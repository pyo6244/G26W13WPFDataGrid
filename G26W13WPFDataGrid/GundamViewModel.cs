using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W13WPFDataGrid;

public partial class GundamViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Gundam> _gundams =
    [
        new("건담", "RX-78-2", "연방군"),
        new("자쿠 II", "MS-06", "지온군")
    ];

    [RelayCommand]
    private void Add() => Gundams.Add(new("건탱크", "RX-75-4", "연방군"));
}