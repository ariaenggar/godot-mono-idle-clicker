using Godot;
using System;

public partial class ButtonScript : Node
{
	public int _scoreValue = 0;
	private Button _ScoreButton;
	private Button _UpgradeButton;
	private Label _scoreLabel;
	private Timer _timer;
	private int _incrementValue = 0;
	
	public override void _Ready()
	{
		GD.Print("Hello from C#");
		_incrementValue = 1;

		_ScoreButton = GetNode<Button>("ScoreButton");
		_ScoreButton.Pressed += _OnScoreButtonClicked;
		
		_UpgradeButton = GetNode<Button>("UpgradeButton");
		_UpgradeButton.Pressed += _OnUpgradeButtonClicked;

		_scoreLabel = GetNode<Label>("ScoreLabel");
		_timer = GetNode<Timer>("ScoreTimer");
		_timer.Start();
	}
	
	private void _OnTimerTimeout()
	{
		this._AddValue(this._incrementValue);
	}
	
	public override void _Process(double delta)
	{
	}
	
	private void _OnScoreButtonClicked()
	{
		this._AddValue(this._incrementValue);
	}

	private void _OnUpgradeButtonClicked()
	{
		this._incrementValue += 1;
	}
	
	private void _AddValue(int addValue)
	{
		GD.Print("AddValue by ",addValue,"; scoreValue is now " + this._scoreValue);
		this._scoreValue += addValue;
		_scoreLabel.Text = this._scoreValue.ToString();
	}
}
