# Dynamic Item Weights

[![Total Downloads](https://img.shields.io/github/downloads/Tosox/SPT-DynamicItemWeights/total.svg?label=Downloads%20(All%20Time))](https://github.com/Tosox/SPT-DynamicItemWeights/releases)
[![Latest Release Downloads](https://img.shields.io/github/downloads/Tosox/SPT-DynamicItemWeights/latest/total.svg?label=Downloads%20(Latest%20Release))](https://github.com/Tosox/SPT-DynamicItemWeights/releases/latest)

## 📜 Description

**Dynamic Item Weights** is a mod for *Single Player Tarkov* that adjusts the weight of items based on their current usage.

## ✨ Features

* Makes medical items, food, drinks, fuel and repair kits lighter as you use them up
* Updates your carried weight as soon as an item is used
* Comes with tare weights for all vanilla items, which you can change or extend

## 📁 Installation

* Download the latest release
* Copy the `BepInEx` folder into your SPT folder
* Start the game

## ⚙️ Configuration

| Setting | Default | Description |
| --- | --- | --- |
| `Enabled` | `true` | Untick to disable dynamic item weights |
| `Default Tare Fraction` | `12%` | Fallback tare weight as fraction of original weight |
| `Verbose Logging` | `false` | Write additional details to the log for troubleshooting |

### Custom tare weights

The tare weight is what an item still weighs once it is fully used up. The mod has [default values](DynamicItemWeights/Resources/tareweights.jsonc) for all vanilla items.
To change them or add modded items, edit `BepInEx/plugins/Tosox.DynamicItemWeights/tareweights.jsonc`, which is created on the first start, and restart the game.

Each entry maps an item ID to its tare weight in kilograms:

```jsonc
{
    "57513f07245977207e26a311": 0.030, // Pack of apple juice
    "5d1b36a186f7742523398433": 2.500  // Metal fuel tank
}
```

Your entries replace the default ones and are not overwritten by updates. Items without any entry use the `Default Tare Fraction`.

## 📝 Changelog

You can check out the latest changes in [`CHANGELOG.md`](CHANGELOG.md).

## 📷 Preview

| Full | Partly used |
| :---: | :---: |
| <img src="readme-res/fuel_full.png" alt="fuel_full" width="400"/> | <img src="readme-res/fuel_used.png" alt="fuel_used" width="400"/> |

## 📄 License

Distributed under the MIT License. See [`LICENSE`](LICENSE) for more information.
