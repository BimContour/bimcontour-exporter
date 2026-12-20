using System;

namespace MaterialDesignThemes.Wpf.Transitions;

internal interface ITransitionEffectSubject
{
	string MatrixTransformName { get; }

	string RotateTransformName { get; }

	string ScaleTransformName { get; }

	string SkewTransformName { get; }

	string TranslateTransformName { get; }

	TimeSpan Offset { get; }
}
