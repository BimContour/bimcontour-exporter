namespace MaterialDesignThemes.Wpf.Transitions;

internal interface IZIndexController
{
	void Stack(params TransitionerSlide[] highestToLowest);
}
