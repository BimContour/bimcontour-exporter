using System.Windows;

namespace MaterialDesignThemes.Wpf.Transitions;

internal interface ITransitionWipe
{
	void Wipe(TransitionerSlide fromSlide, TransitionerSlide toSlide, Point origin, IZIndexController zIndexController);
}
