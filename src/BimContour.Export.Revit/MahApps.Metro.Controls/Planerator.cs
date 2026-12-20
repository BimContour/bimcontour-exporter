using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MahApps.Metro.Controls;

[ContentProperty("Child")]
internal class Planerator : FrameworkElement
{
	public static readonly DependencyProperty RotationXProperty = DependencyProperty.Register("RotationX", typeof(double), typeof(Planerator), new UIPropertyMetadata(0.0, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
	{
		((Planerator)d).UpdateRotation();
	}));

	public static readonly DependencyProperty RotationYProperty = DependencyProperty.Register("RotationY", typeof(double), typeof(Planerator), new UIPropertyMetadata(0.0, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
	{
		((Planerator)d).UpdateRotation();
	}));

	public static readonly DependencyProperty RotationZProperty = DependencyProperty.Register("RotationZ", typeof(double), typeof(Planerator), new UIPropertyMetadata(0.0, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
	{
		((Planerator)d).UpdateRotation();
	}));

	public static readonly DependencyProperty FieldOfViewProperty = DependencyProperty.Register("FieldOfView", typeof(double), typeof(Planerator), new UIPropertyMetadata(45.0, (DependencyObject d, DependencyPropertyChangedEventArgs args) =>
	{
		((Planerator)d).Update3D();
	}, (DependencyObject d, object val) => Math.Min(Math.Max((double)val, 0.5), 179.9)));

	private static readonly Point3D[] Mesh = new Point3D[4]
	{
		new Point3D(0.0, 0.0, 0.0),
		new Point3D(0.0, 1.0, 0.0),
		new Point3D(1.0, 1.0, 0.0),
		new Point3D(1.0, 0.0, 0.0)
	};

	private static readonly Point[] TexCoords = new Point[4]
	{
		new Point(0.0, 1.0),
		new Point(0.0, 0.0),
		new Point(1.0, 0.0),
		new Point(1.0, 1.0)
	};

	private static readonly int[] Indices = new int[6] { 0, 2, 1, 0, 3, 2 };

	private static readonly Vector3D XAxis = new Vector3D(1.0, 0.0, 0.0);

	private static readonly Vector3D YAxis = new Vector3D(0.0, 1.0, 0.0);

	private static readonly Vector3D ZAxis = new Vector3D(0.0, 0.0, 1.0);

	private readonly QuaternionRotation3D quaternionRotation = new QuaternionRotation3D();

	private readonly RotateTransform3D rotationTransform = new RotateTransform3D();

	private readonly ScaleTransform3D scaleTransform = new ScaleTransform3D();

	private Decorator logicalChild;

	private FrameworkElement originalChild;

	private Viewport3D viewport3D;

	private FrameworkElement visualChild;

	private Viewport2DVisual3D frontModel;

	public double RotationX
	{
		get
		{
			return (double)GetValue(RotationXProperty);
		}
		set
		{
			SetValue(RotationXProperty, value);
		}
	}

	public double RotationY
	{
		get
		{
			return (double)GetValue(RotationYProperty);
		}
		set
		{
			SetValue(RotationYProperty, value);
		}
	}

	public double RotationZ
	{
		get
		{
			return (double)GetValue(RotationZProperty);
		}
		set
		{
			SetValue(RotationZProperty, value);
		}
	}

	public double FieldOfView
	{
		get
		{
			return (double)GetValue(FieldOfViewProperty);
		}
		set
		{
			SetValue(FieldOfViewProperty, value);
		}
	}

	public FrameworkElement Child
	{
		get
		{
			return originalChild;
		}
		set
		{
			if (originalChild != value)
			{
				RemoveVisualChild(visualChild);
				RemoveLogicalChild(logicalChild);
				originalChild = value;
				logicalChild = new LayoutInvalidationCatcher
				{
					Child = originalChild
				};
				visualChild = CreateVisualChild();
				AddVisualChild(visualChild);
				AddLogicalChild(logicalChild);
				InvalidateMeasure();
			}
		}
	}

	protected override int VisualChildrenCount
	{
		get
		{
			if (visualChild != null)
			{
				return 1;
			}
			return 0;
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		if (logicalChild != null)
		{
			logicalChild.Measure(availableSize);
			Size desiredSize = logicalChild.DesiredSize;
			visualChild.Measure(desiredSize);
			return desiredSize;
		}
		return new Size(0.0, 0.0);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		if (logicalChild != null)
		{
			logicalChild.Arrange(new Rect(finalSize));
			visualChild.Arrange(new Rect(finalSize));
			Update3D();
		}
		return base.ArrangeOverride(finalSize);
	}

	protected override Visual GetVisualChild(int index)
	{
		return visualChild;
	}

	private FrameworkElement CreateVisualChild()
	{
		MeshGeometry3D geometry = new MeshGeometry3D
		{
			Positions = new Point3DCollection(Mesh),
			TextureCoordinates = new PointCollection(TexCoords),
			TriangleIndices = new Int32Collection(Indices)
		};
		Material material = new DiffuseMaterial(Brushes.White);
		material.SetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty, true);
		VisualBrush visualBrush = new VisualBrush(logicalChild);
		SetCachingForObject(visualBrush);
		Material backMaterial = new DiffuseMaterial(visualBrush);
		rotationTransform.Rotation = quaternionRotation;
		Transform3DGroup transform = new Transform3DGroup
		{
			Children = 
			{
				(Transform3D)scaleTransform,
				(Transform3D)rotationTransform
			}
		};
		GeometryModel3D value = new GeometryModel3D
		{
			Geometry = geometry,
			Transform = transform,
			BackMaterial = backMaterial
		};
		Model3DGroup content = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new DirectionalLight(Colors.White, new Vector3D(0.0, 0.0, -1.0)),
				(Model3D)new DirectionalLight(Colors.White, new Vector3D(0.1, -0.1, 1.0)),
				(Model3D)value
			}
		};
		ModelVisual3D value2 = new ModelVisual3D
		{
			Content = content
		};
		if (frontModel != null)
		{
			frontModel.Visual = null;
		}
		frontModel = new Viewport2DVisual3D
		{
			Geometry = geometry,
			Visual = logicalChild,
			Material = material,
			Transform = transform
		};
		SetCachingForObject(frontModel);
		viewport3D = new Viewport3D
		{
			ClipToBounds = false,
			Children = 
			{
				(Visual3D)value2,
				(Visual3D)frontModel
			}
		};
		UpdateRotation();
		return viewport3D;
	}

	public void Refresh()
	{
		if (logicalChild != null)
		{
			logicalChild.Child = null;
			logicalChild.Child = Child;
			InvalidateVisual();
			InvalidateMeasure();
		}
	}

	private void SetCachingForObject(DependencyObject d)
	{
		RenderOptions.SetCachingHint(d, CachingHint.Cache);
		RenderOptions.SetCacheInvalidationThresholdMinimum(d, 0.5);
		RenderOptions.SetCacheInvalidationThresholdMaximum(d, 2.0);
	}

	private void UpdateRotation()
	{
		Quaternion quaternion = new Quaternion(XAxis, RotationX);
		Quaternion quaternion2 = new Quaternion(YAxis, RotationY);
		Quaternion quaternion3 = new Quaternion(ZAxis, RotationZ);
		quaternionRotation.Quaternion = quaternion * quaternion2 * quaternion3;
	}

	private void Update3D()
	{
		Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(logicalChild);
		double width = descendantBounds.Width;
		double height = descendantBounds.Height;
		double num = FieldOfView * (Math.PI / 180.0);
		double z = width / Math.Tan(num / 2.0) / 2.0;
		viewport3D.Camera = new PerspectiveCamera(new Point3D(width / 2.0, height / 2.0, z), -ZAxis, YAxis, FieldOfView);
		scaleTransform.ScaleX = width;
		scaleTransform.ScaleY = height;
		rotationTransform.CenterX = width / 2.0;
		rotationTransform.CenterY = height / 2.0;
	}
}
