using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace BimContour.Export.Revit.Models.Tree;

public sealed class TreeNode : INotifyPropertyChanged
{
	private class NodeCollection : Collection<TreeNode>
	{
		private TreeNode _owner;

		public NodeCollection(TreeNode owner)
		{
			_owner = owner;
		}

		protected override void ClearItems()
		{
			while (Count != 0)
			{
				RemoveAt(Count - 1);
			}
		}

		protected override void InsertItem(int index, TreeNode item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (item.Parent != _owner)
			{
				if (item.Parent != null)
				{
					item.Parent.Children.Remove(item);
				}
				item._parent = _owner;
				item._index = index;
				for (int i = index; i < Count; i++)
				{
					base[i]._index++;
				}
				base.InsertItem(index, item);
			}
		}

		protected override void RemoveItem(int index)
		{
			TreeNode treeNode = base[index];
			treeNode._parent = null;
			treeNode._index = -1;
			for (int i = index + 1; i < Count; i++)
			{
				base[i]._index--;
			}
			base.RemoveItem(index);
		}

		protected override void SetItem(int index, TreeNode item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			RemoveAt(index);
			InsertItem(index, item);
		}
	}

	private TreeList _tree;

	private INotifyCollectionChanged _childrenSource;

	private int _index = -1;

	private bool _isExpanded;

	private bool _isSelected;

	private TreeNode _parent;

	private object _tag;

	private Collection<TreeNode> _children;

	private ReadOnlyCollection<TreeNode> _nodes;

	internal TreeList Tree => _tree;

	internal INotifyCollectionChanged ChildrenSource
	{
		get
		{
			return _childrenSource;
		}
		set
		{
			if (_childrenSource != null)
			{
				_childrenSource.CollectionChanged -= ChildrenChanged;
			}
			_childrenSource = value;
			if (_childrenSource != null)
			{
				_childrenSource.CollectionChanged += ChildrenChanged;
			}
		}
	}

	public int Index => _index;

	internal bool IsVisible
	{
		get
		{
			for (TreeNode parent = _parent; parent != null; parent = parent.Parent)
			{
				if (!parent.IsExpanded)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsExpandedOnce { get; internal set; }

	public bool HasChildren { get; internal set; }

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (value != IsExpanded)
			{
				Tree.SetIsExpanded(this, value);
				OnPropertyChanged("IsExpanded");
				OnPropertyChanged("IsExpandable");
			}
		}
	}

	public bool IsExpandable
	{
		get
		{
			if (!HasChildren || IsExpandedOnce)
			{
				return Nodes.Count > 0;
			}
			return true;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (value != _isSelected)
			{
				_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public TreeNode Parent => _parent;

	public int Level
	{
		get
		{
			if (_parent == null)
			{
				return -1;
			}
			return _parent.Level + 1;
		}
	}

	public TreeNode PreviousNode
	{
		get
		{
			if (_parent != null)
			{
				int index = Index;
				if (index > 0)
				{
					return _parent.Nodes[index - 1];
				}
			}
			return null;
		}
	}

	public TreeNode NextNode
	{
		get
		{
			if (_parent != null)
			{
				int index = Index;
				if (index < _parent.Nodes.Count - 1)
				{
					return _parent.Nodes[index + 1];
				}
			}
			return null;
		}
	}

	internal TreeNode BottomNode
	{
		get
		{
			TreeNode parent = Parent;
			if (parent != null)
			{
				if (parent.NextNode != null)
				{
					return parent.NextNode;
				}
				return parent.BottomNode;
			}
			return null;
		}
	}

	internal TreeNode NextVisibleNode
	{
		get
		{
			if (IsExpanded && Nodes.Count > 0)
			{
				return Nodes[0];
			}
			TreeNode nextNode = NextNode;
			if (nextNode != null)
			{
				return nextNode;
			}
			return BottomNode;
		}
	}

	public int VisibleChildrenCount => AllVisibleChildren.Count();

	public IEnumerable<TreeNode> AllVisibleChildren
	{
		get
		{
			int level = Level;
			TreeNode node = this;
			while (true)
			{
				node = node.NextVisibleNode;
				if (node != null && node.Level > level)
				{
					yield return node;
					continue;
				}
				break;
			}
		}
	}

	public object Tag => _tag;

	internal Collection<TreeNode> Children => _children;

	public ReadOnlyCollection<TreeNode> Nodes => _nodes;

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	internal void AssignIsExpanded(bool value)
	{
		_isExpanded = value;
	}

	internal TreeNode(TreeList tree, object tag)
	{
		if (tree == null)
		{
			throw new ArgumentNullException("tree");
		}
		_tree = tree;
		_children = new NodeCollection(this);
		_nodes = new ReadOnlyCollection<TreeNode>(_children);
		_tag = tag;
	}

	public override string ToString()
	{
		if (Tag != null)
		{
			return Tag.ToString();
		}
		return base.ToString();
	}

	private void ChildrenChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			if (e.NewItems == null)
			{
				break;
			}
			int num = e.NewStartingIndex;
			int rowIndex = Tree.Rows.IndexOf(this);
			foreach (object newItem in e.NewItems)
			{
				Tree.InsertNewNode(this, newItem, rowIndex, num);
				num++;
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
			if (Children.Count > e.OldStartingIndex)
			{
				RemoveChildAt(e.OldStartingIndex);
			}
			break;
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
		case NotifyCollectionChangedAction.Reset:
			while (Children.Count > 0)
			{
				RemoveChildAt(0);
			}
			Tree.CreateChildrenNodes(this);
			break;
		}
		HasChildren = Children.Count > 0;
		OnPropertyChanged("IsExpandable");
	}

	private void RemoveChildAt(int index)
	{
		TreeNode node = Children[index];
		Tree.DropChildrenRows(node, removeParent: true);
		ClearChildrenSource(node);
		Children.RemoveAt(index);
	}

	private void ClearChildrenSource(TreeNode node)
	{
		node.ChildrenSource = null;
		foreach (TreeNode child in node.Children)
		{
			ClearChildrenSource(child);
		}
	}
}
