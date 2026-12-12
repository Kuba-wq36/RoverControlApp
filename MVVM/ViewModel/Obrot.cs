using Godot;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MQTTnet;
using RoverControlApp.Core.Settings;
using RoverControlApp.MVVM.Model;
using RoverControlApp.Core;

public partial class Obrot : Panel
{
	public float RotSpeed = 1.0f;
	[Export] private Label? _label;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_label == null)
		{
			EventLogger.LogMessage("Obrot", EventLogger.LogLevel.Error, "Przypisz Label w inspektorze");
		}
		PivotOffset = Size / 2;
		MqttNode.Singleton.MessageReceivedAsync += OnMqttMessageReceived;
		
	}
	public override void _ExitTree()
	{
		MqttNode.Singleton.MessageReceivedAsync -= OnMqttMessageReceived;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.

	public override void _UnhandledInput(InputEvent @event)
	{
		
		if (_label == null)
		{
			return;
		}
		if (@event is InputEventKey keyEvent && keyEvent.Pressed)
		{
			switch (keyEvent.Keycode)
			{
				case Key.R:
					_label.AddThemeColorOverride("font_color", Colors.Red);
					break;
				case Key.G:
					_label.AddThemeColorOverride("font_color", Colors.Green);
					break;
				case Key.B:
					_label.AddThemeColorOverride("font_color", Colors.Blue);
					break;

			}
		}
	}
	public override void _Process(double delta)
	{
		Rotation += RotSpeed * (float)delta;

		
	}
	private Task OnMqttMessageReceived(string subTopic, MqttApplicationMessage? msg)
	{
		if (subTopic != LocalSettings.Singleton.Mqtt.TopicZedImuData || msg is null)
			return Task.CompletedTask;
		try
		{
			var data = JsonSerializer.Deserialize<MqttClasses.ZedImuDataRotation>(msg.ConvertPayloadToString());
			if (data is not null)
				CallDeferred(MethodName.ApplyZedImuData, data.RotSpeed, data.Text ?? "");

		}		
		catch (Exception ex)
		{
			EventLogger.LogMessage("Obrot", EventLogger.LogLevel.Error, $"Błąd deserializacji danych ZedImuDataRotation: {ex.Message}");
			
		}
		return Task.CompletedTask;
	}
	private void ApplyZedImuData(float newSpeed, string newText)
	{
		RotSpeed = newSpeed;
		if (_label != null)
		{
			_label.Text = newText;
		}
	}
}
