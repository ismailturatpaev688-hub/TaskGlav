using People.Models;
using System.Collections.Generic;

namespace People;

public partial class MainPage : ContentPage
{
    private Color colorGray = Colors.Gray;
    private Color colorDarkGray = Colors.DarkGray;
	public MainPage()
	{
		InitializeComponent();
	}

    public async void OnNewButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        await App.PersonRepo.AddNewPerson(newPerson.Text);
        statusMessage.Text = App.PersonRepo.StatusMessage;
    }

    public async void OnGetButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        List<Person> people = await App.PersonRepo.GetAllPeople();
        peopleList.ItemsSource = people;
    }

    

    void OnLight(object sender, EventArgs e)
    {
        Resources["btnColor"] = colorGray;
        Resources["bgColor"] = colorDarkGray;
    }

    void OnDark(object sender, EventArgs e)
    {
        Resources["btnColor"] = colorDarkGray;
        Resources["bgColor"] = colorGray;
    }

}

