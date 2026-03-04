namespace Plugin.Maui.XTiltIndicator.Sample;

public partial class SecondPage : ContentPage
{
	public SecondPage()
	{
		InitializeComponent();
        // Initialize default states
        UpdateButtonStates(HorizontalBarsButton, HorizontalGaugeButton);
        UpdateButtonStates(VerticalBarsButton, VerticalGaugeButton);
	}

    private void UpdateButtonStates(Button activeButton, Button inactiveButton)
    {
        activeButton.BackgroundColor = Color.FromArgb("#00d4ff");
        activeButton.TextColor = Colors.Black;

        inactiveButton.BackgroundColor = Color.FromArgb("#2d2d3a");
        inactiveButton.TextColor = Colors.White;
    }

    // Horizontal Pitch Mode handlers
    private void OnHorizontalGaugeClicked(object sender, EventArgs e)
    {
        PreviewIndicator.HorizontalPitch = TPitchType.Gauge;
        UpdateButtonStates(HorizontalGaugeButton, HorizontalBarsButton);
    }

    private void OnHorizontalBarsClicked(object sender, EventArgs e)
    {
        PreviewIndicator.HorizontalPitch = TPitchType.Bars;
        UpdateButtonStates(HorizontalBarsButton, HorizontalGaugeButton);
    }

    // Vertical Pitch Mode handlers
    private void OnVerticalGaugeClicked(object sender, EventArgs e)
    {
        PreviewIndicator.VerticalPitch = TPitchType.Gauge;
        UpdateButtonStates(VerticalGaugeButton, VerticalBarsButton);
    }

    private void OnVerticalBarsClicked(object sender, EventArgs e)
    {
        PreviewIndicator.VerticalPitch = TPitchType.Bars;
        UpdateButtonStates(VerticalBarsButton, VerticalGaugeButton);
    }

    // Pitch Color handlers
    private void OnPitchColorCyanClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchColor = Color.FromArgb("#00d4ff");
    }

    private void OnPitchColorLimeClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchColor = Colors.Lime;
    }

    private void OnPitchColorPurpleClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchColor = Color.FromArgb("#b19cd9");
    }

    // Zero Color handlers
    private void OnZeroColorRedClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchZeroColor = Color.FromArgb("#ff6b6b");
    }

    private void OnZeroColorOrangeClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchZeroColor = Colors.Orange;
    }

    private void OnZeroColorYellowClicked(object sender, EventArgs e)
    {
        PreviewIndicator.PitchZeroColor = Colors.Yellow;
    }

    // Show Value Toggle handler
    private void OnShowValueToggled(object sender, ToggledEventArgs e)
    {
        PreviewIndicator.ShowHorizontalPitchValue = e.Value;
    }
}