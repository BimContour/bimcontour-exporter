using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace BimContour.Export.Revit.Models.Tree;

public class TreeList : ListView
{
	private ITreeModel _model;

	public static readonly DependencyProperty ModelProperty = DependencyProperty.Register("Model", typeof(ITreeModel), typeof(TreeList), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnModelChanged));

	private TreeNode _root;

	internal ObservableCollectionAdv<TreeNode> Rows { get; private set; }

	public ITreeModel Model
	{
		get
		{
			return _model;
		}
		set
		{
			if (_model != value)
			{
				_model = value;
				_root.Children.Clear();
				Rows.Clear();
				CreateChildrenNodes(_root);
			}
		}
	}

	internal TreeNode Root => _root;

	public ReadOnlyCollection<TreeNode> Nodes => Root.Nodes;

	internal TreeNode PendingFocusNode { get; set; }

	public ICollection<TreeNode> SelectedNodes => SelectedItems.Cast<TreeNode>().ToArray();

	public TreeNode SelectedNode
	{
		get
		{
			if (SelectedItems.Count > 0)
			{
				return SelectedItems[0] as TreeNode;
			}
			return null;
		}
	}

	private static void OnModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TreeList treeList)
		{
			treeList.Model = e.NewValue as ITreeModel;
		}
	}

	public TreeList()
	{
		Rows = new ObservableCollectionAdv<TreeNode>();
		_root = new TreeNode(this, null);
		_root.IsExpanded = true;
		ItemsSource = Rows;
		ItemContainerGenerator.StatusChanged += ItemContainerGeneratorStatusChanged;
	}

	private void ItemContainerGeneratorStatusChanged(object sender, EventArgs e)
	{
		if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated && PendingFocusNode != null)
		{
			if (ItemContainerGenerator.ContainerFromItem(PendingFocusNode) is TreeListItem treeListItem)
			{
				treeListItem.Focus();
			}
			PendingFocusNode = null;
		}
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new TreeListItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is TreeListItem;
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		TreeListItem treeListItem = element as TreeListItem;
		TreeNode treeNode = item as TreeNode;
		if (treeListItem != null && treeNode != null)
		{
			treeListItem.Node = item as TreeNode;
			base.PrepareContainerForItemOverride(element, treeNode.Tag);
		}
	}

	internal void SetIsExpanded(TreeNode node, bool value)
	{
		if (value)
		{
			if (!node.IsExpandedOnce)
			{
				node.IsExpandedOnce = true;
				node.AssignIsExpanded(value);
				CreateChildrenNodes(node);
			}
			else
			{
				node.AssignIsExpanded(value);
				CreateChildrenRows(node);
			}
		}
		else
		{
			DropChildrenRows(node, removeParent: false);
			node.AssignIsExpanded(value);
		}
	}

	internal void CreateChildrenNodes(TreeNode node)
	{
		IEnumerable children = GetChildren(node);
		if (children == null)
		{
			return;
		}
		int num = Rows.IndexOf(node);
		node.ChildrenSource = children as INotifyCollectionChanged;
		foreach (object item in children)
		{
			TreeNode treeNode = new TreeNode(this, item);
			treeNode.HasChildren = HasChildren(treeNode);
			node.Children.Add(treeNode);
		}
		Rows.InsertRange(num + 1, node.Children.ToArray());
	}

	private void CreateChildrenRows(TreeNode node)
	{
		int num = Rows.IndexOf(node);
		if (num >= 0 || node == _root)
		{
			TreeNode[] collection = node.AllVisibleChildren.ToArray();
			Rows.InsertRange(num + 1, collection);
		}
	}

	internal void DropChildrenRows(TreeNode node, bool removeParent)
	{
		int num = Rows.IndexOf(node);
		if (num >= 0 || node == _root)
		{
			int num2 = node.VisibleChildrenCount;
			if (removeParent)
			{
				num2++;
			}
			else
			{
				num++;
			}
			Rows.RemoveRange(num, num2);
		}
	}

	private IEnumerable GetChildren(TreeNode parent)
	{
		if (Model != null)
		{
			return Model.GetChildren(parent.Tag);
		}
		return null;
	}

	private bool HasChildren(TreeNode parent)
	{
		if (parent == Root)
		{
			return true;
		}
		if (Model != null)
		{
			return Model.HasChildren(parent.Tag);
		}
		return false;
	}

	internal void InsertNewNode(TreeNode parent, object tag, int rowIndex, int index)
	{
		TreeNode item = new TreeNode(this, tag);
		if (index >= 0 && index < parent.Children.Count)
		{
			parent.Children.Insert(index, item);
		}
		else
		{
			index = parent.Children.Count;
			parent.Children.Add(item);
		}
		Rows.Insert(rowIndex + index + 1, item);
	}
}
