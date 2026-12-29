using Godot;
using System;

public partial class ButtonScript : Node
{
	public int _scoreValue = 0;
	private Button _button;
	private Label _scoreLabel;
	
	public override void _Ready()
	{
		GD.Print("Hello from C#");
		_button = GetNode<Button>("Button");
		_button.Pressed += _OnButtonClicked;
		
		_scoreLabel = GetNode<Label>("ScoreLabel");
	}
	
	public override void _Process(double delta)
	{
		this._AddValue(2);
	}
	
	private void _OnButtonClicked()
	{
		GD.Print("Click from C#");
		this._AddValue(1);
	}
	
	private void _AddValue(int addValue)
	{
		GD.Print("AddValue by ",addValue,"; scoreValue is now " + this._scoreValue);
		this._scoreValue += addValue;
		_scoreLabel.Text = this._scoreValue.ToString();
	}
}
