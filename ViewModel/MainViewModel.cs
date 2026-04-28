using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class MainViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Teacher> Teachers { get; }
    public ObservableCollection<Group> Groups { get; }
    public ObservableCollection<Subject> Subjects { get; }

    private Teacher _selectedTeacher;
    public Teacher SelectedTeacher
    {
        get => _selectedTeacher;
        set
        {
            _selectedTeacher = value;
            OnPropertyChanged();
            UpdateRelatedGroups();
            UpdateSubjectsByTeacherAndGroup();
        }
    }

    private Group _selectedGroup;
    public Group SelectedGroup
    {
        get => _selectedGroup;
        set
        {
            _selectedGroup = value;
            OnPropertyChanged();
            UpdateSubjectsByTeacherAndGroup();
        }
    }

    private ObservableCollection<Group> _relatedGroups = new();
    public ObservableCollection<Group> RelatedGroups
    {
        get => _relatedGroups;
        set { _relatedGroups = value; OnPropertyChanged(); }
    }

    private ObservableCollection<Subject> _relatedSubjects = new();
    public ObservableCollection<Subject> RelatedSubjects
    {
        get => _relatedSubjects;
        set { _relatedSubjects = value; OnPropertyChanged(); }
    }

    public MainViewModel()
    {
        Teachers = new ObservableCollection<Teacher>(MemoryRepository.Teachers);
        Groups = new ObservableCollection<Group>(MemoryRepository.Groups);
        Subjects = new ObservableCollection<Subject>(MemoryRepository.Subjects);
    }

    private void UpdateSubjectsByTeacherAndGroup()
    {
        if (SelectedTeacher != null && SelectedGroup != null)
        {
            RelatedSubjects = new ObservableCollection<Subject>(
                MemoryRepository.GetSubjectsByTeacherAndGroup(SelectedTeacher, SelectedGroup));
        }
    }

    private void UpdateRelatedGroups()
    {
        if (SelectedTeacher != null)
        {
            RelatedGroups = new ObservableCollection<Group>(
                MemoryRepository.GetGroupsByTeacher(SelectedTeacher));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string prop = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}
