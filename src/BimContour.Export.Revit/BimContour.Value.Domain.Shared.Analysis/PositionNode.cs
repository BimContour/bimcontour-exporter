using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using BimContourCore.Storage.Shared;

namespace BimContour.Value.Domain.Shared.Analysis;

internal abstract class PositionNode : CostNode
{
	private sealed class TreeNumerator
	{
		private readonly PositionNode _current;

		private List<TreeNumerator> _children;

		private TreeNumerator(PositionNode node)
		{
			_current = node;
		}

		public static void GenerateNumbers<TPositionNode>(IReadOnlyCollection<TPositionNode> nodes) where TPositionNode : PositionNode
		{
			TreeNumerator treeNumerator = new TreeNumerator(null);
			treeNumerator.GenerateTree(nodes, withoutNotActive: false);
			treeNumerator.SetNumbers((PositionNode node) => node.ApprovedNumbers, (PositionNode node, IReadOnlyCollection<int> newNumbers) =>
			{
				node.ApprovedNumbers = newNumbers;
			});
			treeNumerator = new TreeNumerator(null);
			treeNumerator.GenerateTree(nodes, withoutNotActive: true);
			treeNumerator.SetNumbers((PositionNode node) => node.ApprovedNumbersWithoutParents, (PositionNode node, IReadOnlyCollection<int> newNumbers) =>
			{
				node.ApprovedNumbersWithoutParents = newNumbers;
			});
		}

		private void GenerateTree<TPositionNode>(IEnumerable<TPositionNode> nodes, bool withoutNotActive) where TPositionNode : PositionNode
		{
			if (nodes == null)
			{
				return;
			}
			IEnumerable<PositionNode> source;
			if (!withoutNotActive)
			{
				source = nodes;
			}
			else
			{
				source = GetNextLevelPositionNodes(nodes);
			}
			_children = source.Select((PositionNode node) => new TreeNumerator(node)).ToList();
			foreach (TreeNumerator child in _children)
			{
				child.GenerateTree(child._current.GetChildren(), withoutNotActive);
			}
		}

		private static IEnumerable<PositionNode> GetNextLevelPositionNodes<TPositionNode>(IEnumerable<TPositionNode> nodes) where TPositionNode : PositionNode
		{
			if (nodes == null)
			{
				yield break;
			}
			foreach (TPositionNode node in nodes)
			{
				if (node.IsActive)
				{
					yield return node;
					continue;
				}
				IEnumerable<PositionNode> nextLevelPositionNodes = GetNextLevelPositionNodes(node.GetChildren());
				foreach (PositionNode item in nextLevelPositionNodes)
				{
					yield return item;
				}
			}
		}

		private void SetNumbers(Func<PositionNode, IReadOnlyCollection<int>> getNumbers, Action<PositionNode, IReadOnlyCollection<int>> setNumbers)
		{
			if (_children == null)
			{
				return;
			}
			IReadOnlyCollection<int> readOnlyCollection;
			if (_current != null)
			{
				readOnlyCollection = getNumbers(_current);
			}
			else
			{
				IReadOnlyCollection<int> readOnlyCollection2 = new List<int>();
				readOnlyCollection = readOnlyCollection2;
			}
			IReadOnlyCollection<int> source = readOnlyCollection;
			int num = (from existNumbers in _children.Select((TreeNumerator child) => child._current).Select(getNumbers)
				where existNumbers != null
				select existNumbers.Last()).Concat(new int[1]).Max();
			foreach (TreeNumerator child in _children)
			{
				if (getNumbers(child._current) == null)
				{
					List<int> list = source.ToList();
					num++;
					list.Add(num);
					setNumbers(child._current, list);
				}
				child.SetNumbers(getNumbers, setNumbers);
			}
		}
	}

	public Guid ExternalGuid { get; set; }

	public new double FullTotalCost { get; set; }

	public decimal Factor { get; set; } = 1m;

	public List<InstanceNode> Elements { get; set; }

	[OmitWhenNull(null)]
	public List<Guid> ElementGuids { get; set; }

	public bool IsActive { get; set; }

	public bool IsFinite { get; set; }

	public Guid CatalogId { get; set; }

	public string CatalogName { get; set; }

	public string Code { get; set; }

	[OmitWhenNull(null)]
	public string Desc { get; set; }

	public virtual string ColorString { get; set; }

	[OmitWhenNull(null)]
	public string Hash { get; set; }

	[JsonInclude]
	[OmitWhenNull(null)]
	public IReadOnlyCollection<int> ApprovedNumbers { get; private set; }

	[JsonInclude]
	[OmitWhenNull(null)]
	public IReadOnlyCollection<int> ApprovedNumbersWithoutParents { get; private set; }

	public PositionNode()
	{
	}

	public abstract List<PositionNode> GetChildren();

	public abstract void AddChildren(List<PositionNode> children);

	public void SetNumbersFromApproved(PositionNode approvedPositionNode)
	{
		ApprovedNumbers = approvedPositionNode.ApprovedNumbers;
		ApprovedNumbersWithoutParents = approvedPositionNode.ApprovedNumbersWithoutParents;
	}

	public static void GenerateApprovedNumbers<TPositionNode>(IReadOnlyCollection<TPositionNode> positions) where TPositionNode : PositionNode
	{
		TreeNumerator.GenerateNumbers(positions);
	}
}
