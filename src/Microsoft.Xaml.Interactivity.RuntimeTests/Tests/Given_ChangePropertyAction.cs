using System;
using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xaml.Interactivity;
using Uno.UI.RuntimeTests;

namespace Microsoft.Xaml.Interactivity.RuntimeTests.Tests;

[TestClass]
[RunsOnUIThread]
public class Given_ChangePropertyAction
{
	[TestMethod]
	public void When_Culture_Uses_Decimal_Comma_Converts_Number()
	{
		var originalCulture = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("de-DE", false);

			var target = new Border();
			var action = new ChangePropertyAction { PropertyName = new PropertyPath(nameof(Border.Width)), Value = 1.5f };
			action.Execute(target, null);

			Assert.AreEqual(1.5, target.Width);
		}
		finally
		{
			CultureInfo.CurrentCulture = originalCulture;
		}
	}

	[TestMethod]
	public void When_Value_Is_Out_Of_Range_Throws_ArgumentException()
	{
		var target = new TextBox();
		var action = new ChangePropertyAction { PropertyName = new PropertyPath(nameof(TextBox.MaxLength)), Value = "3000000000" };

		var ex = Assert.ThrowsExactly<ArgumentException>(() => action.Execute(target, null));

		Assert.IsInstanceOfType<OverflowException>(ex.InnerException);
	}
}
