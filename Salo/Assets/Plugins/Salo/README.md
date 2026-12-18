# Salo

_v0.4.0_

Salo is a Unity codebase architecture framework. It provides a bootstrapped scene system that works in the Editor too.

It also includes these optional features:
- A decoupled data system, built on ScriptableObjects, that shares data across components and scenes
- Resource loading that spreads its work over frames, so the framerate stays up while loading
- An alternative to `DontDestroyOnLoad` singletons
- An event bus to drive logic flow between systems without coupling them
- Data persistence that's flexible and easy to implement
- Small Editor tools, and more...

([GitHub repository](https://github.com/Salo-Unity-Framework/Salo))
([Link to Manual](https://www.notion.so/Salo-Manual-1d15eb3be3278058876cd7eb3bf055b4))

## Requirements
- Unity 6000.7 or later
- Addressables. Installing Salo through the Package Manager installs it too.
- [UniTask](https://github.com/Cysharp/UniTask) 2.5.11 or later

## Install
1. Install UniTask first, since the Package Manager can't install it for you. In the Package Manager window, click **Install package from git URL...**, and enter:
   `https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask`
2. Install Salo the same way, with:
   `https://github.com/Salo-Unity-Framework/Salo.git?path=Salo/Assets/Plugins/Salo#v0.4.0`

The `#v0.4.0` at the end pins the version. Without it, a later re-resolve can move your project to a newer Salo with breaking changes. To upgrade, change the tag.

Each release also has a .unitypackage on the [Releases](https://github.com/Salo-Unity-Framework/Salo/releases) page. The Manual covers installing it, and setting up a project.

## AI coding assistants
Salo has a skill for AI coding assistants. The skill is private, and isn't part of Salo's repository or package. Contact the author to get access to it.

## Feature project
This example project has details on the framework's features with usage examples:

https://github.com/Salo-Unity-Framework/Bukhumwe

Its README says which Salo version it uses.

## License
This framework is licensed under the MIT license. If you use it in a released product, consider crediting:

`Salo by Vanlal Hriata`

or 

`Salo Unity framework by Vanlal Hriata`

---

[Support the author!](https://ko-fi.com/vanlalhriata)
