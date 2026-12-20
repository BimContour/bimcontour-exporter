using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.AnalysisTree;
using BimContour.Export.Revit.Models.AnalysisTree.ComplexCheck;
using BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;
using BimContour.Export.Revit.Models.CheckInfo;
using BimContour.Export.Revit.Models.Tree;

namespace BimContour.Export.Revit.Utils.CheckInfo;

public static class CheckInfoTreeBuilder
{
	public static TreeModel BuildFromAnalysisSelection(IEnumerable<TreeNode> selectedNodes, Document document)
	{
		TreeModel treeModel = new TreeModel();
		List<TreeNode> list = selectedNodes?.Where((TreeNode n) => n?.Tag != null).ToList() ?? new List<TreeNode>();
		if (list.Count == 0)
		{
			return treeModel;
		}
		Dictionary<CategoryTreeItem, Dictionary<TypeTreeItem, HashSet<InstanceTreeItem>>> dictionary = new Dictionary<CategoryTreeItem, Dictionary<TypeTreeItem, HashSet<InstanceTreeItem>>>();
		foreach (TreeNode item in list)
		{
			object tag = item.Tag;
			if (!(tag is InstanceTreeItem instance))
			{
				if (!(tag is TypeTreeItem typeTreeItem))
				{
					if (!(tag is CategoryTreeItem categoryTreeItem))
					{
						continue;
					}
					foreach (TypeTreeItem item2 in from t in categoryTreeItem.Children.OfType<TypeTreeItem>()
						where t.IsVisible
						select t)
					{
						foreach (InstanceTreeItem item3 in from i in item2.Children.OfType<InstanceTreeItem>()
							where i.IsVisible
							select i)
						{
							AddAnalysisInstance(dictionary, item3, item2, categoryTreeItem);
						}
					}
					continue;
				}
				foreach (InstanceTreeItem item4 in from i in typeTreeItem.Children.OfType<InstanceTreeItem>()
					where i.IsVisible
					select i)
				{
					AddAnalysisInstance(dictionary, item4, typeTreeItem, item.Parent?.Tag as CategoryTreeItem);
				}
			}
			else
			{
				AddAnalysisInstance(dictionary, instance, item.Parent?.Tag as TypeTreeItem, item.Parent?.Parent?.Tag as CategoryTreeItem);
			}
		}
		foreach (KeyValuePair<CategoryTreeItem, Dictionary<TypeTreeItem, HashSet<InstanceTreeItem>>> item5 in dictionary)
		{
			CheckInfoRow checkInfoRow = new CheckInfoRow($"{item5.Key.Name} ({item5.Value.Values.Sum((HashSet<InstanceTreeItem> s) => s.Count)})", "category");
			foreach (KeyValuePair<TypeTreeItem, HashSet<InstanceTreeItem>> item6 in item5.Value)
			{
				CheckInfoRow checkInfoRow2 = new CheckInfoRow(item6.Key.Name, "type");
				foreach (InstanceTreeItem item7 in item6.Value)
				{
					checkInfoRow2.Children.Add(CreateAnalysisInstanceRow(item7, document));
				}
				checkInfoRow.Children.Add(checkInfoRow2);
			}
			treeModel.Tree.Children.Add(checkInfoRow);
		}
		return treeModel;
	}

	public static TreeModel BuildFromComplexSelection(IEnumerable<TreeNode> selectedNodes, Document document)
	{
		TreeModel treeModel = new TreeModel();
		List<TreeNode> list = selectedNodes?.Where((TreeNode n) => n?.Tag != null).ToList() ?? new List<TreeNode>();
		if (list.Count == 0)
		{
			return treeModel;
		}
		foreach (TreeNode item in list)
		{
			CheckInfoRow checkInfoRow = CloneComplexNode(item.Tag, document);
			if (checkInfoRow != null)
			{
				treeModel.Tree.Children.Add(checkInfoRow);
			}
		}
		return treeModel;
	}

	public static TreeModel BuildFromCollisionSelection(IEnumerable<TreeNode> selectedNodes, IReadOnlyList<string> attributeNames)
	{
		TreeModel treeModel = new TreeModel();
		List<TreeNode> list = selectedNodes?.Where((TreeNode n) => n?.Tag != null).ToList() ?? new List<TreeNode>();
		if (list.Count == 0)
		{
			return treeModel;
		}
		Dictionary<CollisionConflictTreeItem, TreeNode> dictionary = new Dictionary<CollisionConflictTreeItem, TreeNode>();
		foreach (TreeNode item in list)
		{
			object tag = item.Tag;
			if (!(tag is CollisionElementTreeItem))
			{
				if (!(tag is CollisionConflictTreeItem key))
				{
					if (!(tag is CollisionGroupTreeItem))
					{
						if (!(tag is CollisionMatrixRootTreeItem))
						{
							continue;
						}
						foreach (TreeNode node in item.Nodes)
						{
							foreach (TreeNode node2 in node.Nodes)
							{
								if (node2.Tag is CollisionConflictTreeItem { IsVisible: not false } collisionConflictTreeItem)
								{
									dictionary[collisionConflictTreeItem] = node2;
								}
							}
						}
						continue;
					}
					foreach (TreeNode node3 in item.Nodes)
					{
						if (node3.Tag is CollisionConflictTreeItem { IsVisible: not false } collisionConflictTreeItem2)
						{
							dictionary[collisionConflictTreeItem2] = node3;
						}
					}
				}
				else
				{
					dictionary[key] = item;
				}
			}
			else if (item.Parent?.Tag is CollisionConflictTreeItem key2)
			{
				dictionary[key2] = item.Parent;
			}
		}
		Dictionary<CollisionMatrixRootTreeItem, Dictionary<CollisionGroupTreeItem, List<CollisionConflictTreeItem>>> dictionary2 = new Dictionary<CollisionMatrixRootTreeItem, Dictionary<CollisionGroupTreeItem, List<CollisionConflictTreeItem>>>();
		foreach (KeyValuePair<CollisionConflictTreeItem, TreeNode> item2 in dictionary)
		{
			TreeNode parent = item2.Value.Parent;
			TreeNode treeNode = parent?.Parent;
			CollisionGroupTreeItem collisionGroupTreeItem = parent?.Tag as CollisionGroupTreeItem;
			CollisionMatrixRootTreeItem collisionMatrixRootTreeItem = treeNode?.Tag as CollisionMatrixRootTreeItem;
			if (collisionGroupTreeItem != null)
			{
				if (collisionMatrixRootTreeItem == null)
				{
					collisionMatrixRootTreeItem = new CollisionMatrixRootTreeItem(item2.Key.RootName ?? collisionGroupTreeItem.MatrixName ?? collisionGroupTreeItem.Name);
				}
				if (!dictionary2.TryGetValue(collisionMatrixRootTreeItem, out var value))
				{
					value = (dictionary2[collisionMatrixRootTreeItem] = new Dictionary<CollisionGroupTreeItem, List<CollisionConflictTreeItem>>());
				}
				if (!value.TryGetValue(collisionGroupTreeItem, out var value2))
				{
					value2 = (value[collisionGroupTreeItem] = new List<CollisionConflictTreeItem>());
				}
				if (!value2.Contains(item2.Key))
				{
					value2.Add(item2.Key);
				}
			}
		}
		foreach (KeyValuePair<CollisionMatrixRootTreeItem, Dictionary<CollisionGroupTreeItem, List<CollisionConflictTreeItem>>> item3 in dictionary2)
		{
			CheckInfoRow checkInfoRow = new CheckInfoRow(item3.Key.Name, "root");
			foreach (KeyValuePair<CollisionGroupTreeItem, List<CollisionConflictTreeItem>> item4 in item3.Value)
			{
				CheckInfoRow checkInfoRow2 = CreateCollisionGroupRow(item4.Key);
				foreach (CollisionConflictTreeItem item5 in item4.Value)
				{
					checkInfoRow2.Children.Add(CreateCollisionConflictRow(item5, item4.Key, attributeNames));
				}
				checkInfoRow.Children.Add(checkInfoRow2);
			}
			treeModel.Tree.Children.Add(checkInfoRow);
		}
		return treeModel;
	}

	private static void AddAnalysisInstance(Dictionary<CategoryTreeItem, Dictionary<TypeTreeItem, HashSet<InstanceTreeItem>>> categories, InstanceTreeItem instance, TypeTreeItem type, CategoryTreeItem category)
	{
		if (type != null && category != null)
		{
			if (!categories.TryGetValue(category, out var value))
			{
				value = (categories[category] = new Dictionary<TypeTreeItem, HashSet<InstanceTreeItem>>());
			}
			if (!value.TryGetValue(type, out var value2))
			{
				value2 = (value[type] = new HashSet<InstanceTreeItem>());
			}
			value2.Add(instance);
		}
	}

	private static CheckInfoRow CreateAnalysisInstanceRow(InstanceTreeItem instance, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(instance.Name, "instance");
		ElementSelectionInfo elementSelectionInfo = null;
		if (instance.ElementId != null)
		{
			elementSelectionInfo = new ElementSelectionInfo(instance.ElementId, document, null, instance.ElementIsFound);
			checkInfoRow.ElementInfos.Add(elementSelectionInfo);
		}
		List<ElementCheckFailure> list = instance.CheckFailures ?? new List<ElementCheckFailure>();
		if (list.Count > 0)
		{
			checkInfoRow.PositionCode = JoinDistinct(list.Select((ElementCheckFailure f) => f.PositionCode));
			checkInfoRow.PositionName = JoinDistinct(list.Select((ElementCheckFailure f) => f.PositionName));
		}
		foreach (ElementCheckFailure item in list)
		{
			string text = (string.IsNullOrWhiteSpace(item.ControlPoint) ? ((LocalizationManager.Instance.Localize("ControlPointColumn") as string) ?? "Контрольная точка") : item.ControlPoint);
			CheckInfoRow checkInfoRow2 = new CheckInfoRow(text, "control-point")
			{
				ControlPoint = text,
				Description = (item.Description ?? string.Empty)
			};
			if (elementSelectionInfo != null)
			{
				checkInfoRow2.ElementInfos.Add(elementSelectionInfo);
			}
			checkInfoRow.Children.Add(checkInfoRow2);
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CloneComplexNode(object tag, Document document)
	{
		if (!(tag is TestElementTreeItem element))
		{
			if (!(tag is ElementGroupTreeItem elementGroupTreeItem))
			{
				if (!(tag is ComplexResultTreeItem result))
				{
					if (!(tag is ComplexPositionTreeItem position))
					{
						if (tag is RelationGroupTreeItem relation)
						{
							return CreateComplexRelationRow(relation, document);
						}
						return null;
					}
					return CreateComplexPositionRow(position, document);
				}
				return CreateComplexResultRow(result, document);
			}
			return CreateComplexGroupRow(elementGroupTreeItem, document);
		}
		return CreateComplexElementRow(element, document);
	}

	private static CheckInfoRow CreateComplexPositionRow(ComplexPositionTreeItem position, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(position.Name, "position")
		{
			TestName = JoinTestNames(position.FailedTestNames)
		};
		foreach (TreeItem child in position.Children)
		{
			CheckInfoRow checkInfoRow2 = CloneComplexNode(child, document);
			if (checkInfoRow2 != null)
			{
				checkInfoRow.Children.Add(checkInfoRow2);
			}
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CreateComplexResultRow(ComplexResultTreeItem result, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(result.Name, "result");
		foreach (TreeItem child in result.Children)
		{
			CheckInfoRow checkInfoRow2 = CloneComplexNode(child, document);
			if (checkInfoRow2 != null)
			{
				checkInfoRow.Children.Add(checkInfoRow2);
			}
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CreateComplexGroupRow(ElementGroupTreeItem group, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(group.Name, "group")
		{
			TestName = JoinTestNames(group.FailedTestNames)
		};
		foreach (TreeItem child in group.Children)
		{
			CheckInfoRow checkInfoRow2 = CloneComplexNode(child, document);
			if (checkInfoRow2 != null)
			{
				checkInfoRow.Children.Add(checkInfoRow2);
			}
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CreateComplexRelationRow(RelationGroupTreeItem relation, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(relation.Name, "relation-group")
		{
			TestName = JoinTestNames(relation.FailedTestNames)
		};
		foreach (TreeItem child in relation.Children)
		{
			CheckInfoRow checkInfoRow2 = CloneComplexNode(child, document);
			if (checkInfoRow2 != null)
			{
				checkInfoRow.Children.Add(checkInfoRow2);
			}
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CreateComplexElementRow(TestElementTreeItem element, Document document)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(element.Name, "test-element")
		{
			TestName = JoinTestNames(element.FailedTestNames)
		};
		if (element.ElementId != null)
		{
			checkInfoRow.ElementInfos.Add(new ElementSelectionInfo(element.ElementId, document, null, element.ElementIsFound));
		}
		foreach (TreeItem child in element.Children)
		{
			CheckInfoRow checkInfoRow2 = CloneComplexNode(child, document);
			if (checkInfoRow2 != null)
			{
				checkInfoRow.Children.Add(checkInfoRow2);
			}
		}
		return checkInfoRow;
	}

	private static string JoinTestNames(IEnumerable<string> testNames)
	{
		if (testNames == null)
		{
			return string.Empty;
		}
		return string.Join("; ", testNames.Where((string n) => !string.IsNullOrWhiteSpace(n)).Distinct());
	}

	private static CheckInfoRow CreateCollisionGroupRow(CollisionGroupTreeItem group)
	{
		return new CheckInfoRow(group.Name, "collision-group")
		{
			CheckType = (group.CollisionType ?? string.Empty),
			CheckMethod = (group.IntersectionType ?? string.Empty),
			Tolerance = FormatNumber(group.Gap)
		};
	}

	private static CheckInfoRow CreateCollisionConflictRow(CollisionConflictTreeItem conflict, CollisionGroupTreeItem group, IReadOnlyList<string> attributeNames)
	{
		CheckInfoRow checkInfoRow = new CheckInfoRow(conflict.Name, "collision-conflict")
		{
			IsConflict = true,
			ConflictPoint = conflict.Point,
			CheckType = (group?.CollisionType ?? string.Empty),
			CheckMethod = (group?.IntersectionType ?? string.Empty),
			Tolerance = FormatNumber(group?.Gap ?? conflict.Gap),
			Distance = FormatNumber(conflict.Distance),
			Volume = FormatNumber(conflict.Volume),
			Status = CollisionStatusHelper.Localize(conflict.CollisionStatus),
			Responsible = (conflict.Responsible ?? string.Empty),
			Comment = (conflict.Comment ?? string.Empty)
		};
		foreach (CollisionElementTreeItem item in conflict.Children.OfType<CollisionElementTreeItem>())
		{
			checkInfoRow.Children.Add(CreateCollisionElementRow(item, attributeNames));
			checkInfoRow.ElementInfos.Add(new ElementSelectionInfo(item.ElementId, item.Document, item.LinkInstance, item.ElementIsFound));
		}
		return checkInfoRow;
	}

	private static CheckInfoRow CreateCollisionElementRow(CollisionElementTreeItem element, IReadOnlyList<string> attributeNames)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (attributeNames != null)
		{
			foreach (string name in attributeNames)
			{
				UserAttribute userAttribute = element.UserAttributes?.FirstOrDefault((UserAttribute a) => a.Name == name);
				dictionary[name] = userAttribute?.Value ?? string.Empty;
			}
		}
		return new CheckInfoRow(element.DisplayName, "element-intersect")
		{
			LevelName = (element.Level?.Name ?? string.Empty),
			AttributeValues = dictionary,
			ElementInfos = 
			{
				new ElementSelectionInfo(element.ElementId, element.Document, element.LinkInstance, element.ElementIsFound)
			}
		};
	}

	private static string JoinDistinct(IEnumerable<string> values)
	{
		List<string> values2 = values?.Where((string v) => !string.IsNullOrWhiteSpace(v)).Distinct().ToList() ?? new List<string>();
		return string.Join("\n", values2);
	}

	private static string FormatNumber(double value)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			return string.Empty;
		}
		return value.ToString("0.####", CultureInfo.InvariantCulture);
	}
}
