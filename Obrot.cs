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
	private Label? _label;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_label = GetNodeOrNull<Label>("Label");
		if (_label == null)
		{
			GD.PrintErr("Nie znaleziono Label");
		}
		MqttNode.Singleton.MessageReceivedAsync += OnMqttMessageReceived;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Rotation += RotSpeed * (float)delta;

		if (_label == null)
		{
			return;
		}
		if (Input.IsKeyPressed(Key.R))
		{
			_label.Modulate = Colors.Red;
		}
		else if (Input.IsKeyPressed(Key.G)) {
			_label.Modulate = Colors.Green;
		}
		else if (Input.IsKeyPressed(Key.B))
		{
			_label.Modulate = Colors.Blue;
		}
	}
	private void ApplyZedImuData(float newSpeed, string newText)
	{
		RotSpeed = newSpeed;
		if (_label != null)
		{
			_label.Text = newText;
		}
	}
	private Task OnMqttMessageReceived(string subTopic, MqttApplicationMessage? msg)
	{
		if (string.IsNullOrEmpty(LocalSettings.Singleton.Mqtt.TopicZedImuData) ||
			subTopic != LocalSettings.Singleton.Mqtt.TopicZedImuData)
		{
			return Task.CompletedTask;
    }

    if (msg is null || msg.PayloadSegment.Count == 0)
		{
			return Task.CompletedTask;
		}
	string jsonText = Encoding.UTF8.GetString(
		msg.PayloadSegment.Array!, msg.PayloadSegment.Offset, msg.PayloadSegment.Count);
	ZedImuData? data = JsonSerializer.Deserialize<ZedImuData>(jsonText);
	if (data != null)
		{
			CallDeferred(MethodName.ApplyZedImuData, data.RotSpeed, data.Text ?? string.Empty);
		}
		return Task.CompletedTask;
}
}
