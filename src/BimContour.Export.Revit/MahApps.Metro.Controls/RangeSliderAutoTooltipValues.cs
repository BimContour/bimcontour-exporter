using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MahApps.Metro.Controls;

internal class RangeSliderAutoTooltipValues : INotifyPropertyChanged
{
	private string lowerValue;

	private string upperValue;

	public string LowerValue
	{
		get
		{
			return lowerValue;
		}
		set
		{
			if (!value.Equals(lowerValue))
			{
				lowerValue = value;
				OnPropertyChanged("LowerValue");
			}
		}
	}

	public string UpperValue
	{
		get
		{
			return upperValue;
		}
		set
		{
			if (!value.Equals(upperValue))
			{
				upperValue = value;
				OnPropertyChanged("UpperValue");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal RangeSliderAutoTooltipValues(RangeSlider rangeSlider)
	{
		UpdateValues(rangeSlider);
	}

	internal void UpdateValues(RangeSlider rangeSlider)
	{
		LowerValue = rangeSlider.GetToolTipNumber(rangeSlider.LowerValue);
		UpperValue = rangeSlider.GetToolTipNumber(rangeSlider.UpperValue);
	}

	public override string ToString()
	{
		return LowerValue + " - " + UpperValue;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
