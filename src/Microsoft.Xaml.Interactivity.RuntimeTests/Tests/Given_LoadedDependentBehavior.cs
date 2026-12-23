using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xaml.Interactivity;
using Uno.UI.RuntimeTests;

namespace Microsoft.Xaml.Interactivity.RuntimeTests.Tests;

[TestClass]
[RunsOnUIThread]
public class Given_LoadedDependentBehavior
{
	[TestMethod]
	public async Task When_Element_Loads_And_Unloads_Hooks_Are_Paired()
	{
		var behavior = new RecordingBehavior();
		var element = new Border { Width = 100, Height = 100 };
		var host = new Grid { Children = { element } };
		Interaction.GetBehaviors(element).Add(behavior);

		Assert.AreEqual(0, behavior.Calls.Count);

		UnitTestsUIContentHelper.Content = host;
		await UnitTestsUIContentHelper.WaitForLoaded(element);
		await UnitTestsUIContentHelper.WaitForIdle();

		CollectionAssert.AreEqual(new[] { ("Loaded", (FrameworkElement)element, true) }, behavior.Calls);

		host.Children.Remove(element);
		await UnitTestsUIContentHelper.WaitForIdle();

		CollectionAssert.AreEqual(
			new[] { ("Loaded", (FrameworkElement)element, true), ("Unloaded", element, false) },
			behavior.Calls);
	}

	[TestMethod]
	public async Task When_Attached_To_Loaded_Element_Hooks_Run_Synchronously()
	{
		var behavior = new RecordingBehavior();
		var element = new Border { Width = 100, Height = 100 };
		UnitTestsUIContentHelper.Content = element;
		await UnitTestsUIContentHelper.WaitForLoaded(element);

		behavior.Attach(element);
		CollectionAssert.AreEqual(new[] { ("Loaded", (FrameworkElement)element, true) }, behavior.Calls);

		behavior.Detach();
		CollectionAssert.AreEqual(
			new[] { ("Loaded", (FrameworkElement)element, true), ("Unloaded", element, false) },
			behavior.Calls);
	}

	private sealed class RecordingBehavior : LoadedDependentBehavior<FrameworkElement>
	{
		public List<(string Hook, FrameworkElement Element, bool IsLoaded)> Calls { get; } = new();

		protected override void OnAssociatedObjectLoaded(FrameworkElement associatedObject)
			=> Calls.Add(("Loaded", associatedObject, IsAssociatedObjectLoaded));

		protected override void OnAssociatedObjectUnloaded(FrameworkElement associatedObject)
			=> Calls.Add(("Unloaded", associatedObject, IsAssociatedObjectLoaded));
	}
}
