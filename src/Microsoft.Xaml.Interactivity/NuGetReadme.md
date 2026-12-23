# Uno.Microsoft.Xaml.Behaviors.WinUI.Managed

The [Uno Platform](https://platform.uno) port of [XAML Behaviors](https://github.com/microsoft/XamlBehaviors) (`Microsoft.Xaml.Behaviors.WinUI.Managed`), for iOS, Android, WebAssembly and Desktop (Skia).

Behaviors encapsulate reusable functionality for elements, which you add in XAML without extra imperative code:

```xml
<Button xmlns:i="using:Microsoft.Xaml.Interactivity"
        xmlns:core="using:Microsoft.Xaml.Interactions.Core">
    <i:Interaction.Behaviors>
        <core:EventTriggerBehavior EventName="Click">
            <core:InvokeCommandAction Command="{Binding SaveCommand}" />
        </core:EventTriggerBehavior>
    </i:Interaction.Behaviors>
</Button>
```

## Versioning

Versions mirror the upstream WinUI package: `3.1.0-preview2-uno.N` is upstream `3.1.0-preview2` plus Uno build `N`.

## Windows App SDK

On the `-windows` target, reference Microsoft's package instead:

```xml
<ItemGroup Condition="$(TargetFramework.Contains('-windows'))">
  <PackageReference Include="Microsoft.Xaml.Behaviors.WinUI.Managed" Version="3.1.0-preview2" />
</ItemGroup>
<ItemGroup Condition="!$(TargetFramework.Contains('-windows'))">
  <PackageReference Include="Uno.Microsoft.Xaml.Behaviors.WinUI.Managed" Version="3.1.0-preview2-uno.2" />
</ItemGroup>
```

Source code and issues: https://github.com/unoplatform/Uno.XamlBehaviors
