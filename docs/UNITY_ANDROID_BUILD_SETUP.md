# REALMWIDE Unity Android build setup

The Unity project targets Unity 6000.0.32f1 and Android ARM64.

## Required GitHub Actions secrets

For a Unity Personal license with GameCI v4, configure these repository Actions secrets:

- `UNITY_LICENSE`: the contents of the valid Unity `.ulf` license file.
- `UNITY_EMAIL`: the email address of the Unity account associated with that license.
- `UNITY_PASSWORD`: the password for that Unity account.

A non-empty placeholder is not a valid license. The workflow checks that all three secrets exist, but Unity/GameCI performs the actual license validation during activation.

Do not commit license files or credentials to the repository, and do not paste them into pull requests or chat.

## Build workflow

The `Unity Android build` workflow runs for pull requests targeting the Unity integration branches and for pushes to the configured integration branches. It calls:

`Citygame.Editor.CitygameAndroidBuild.Build`

The build script generates the foundation scene, configures Android ARM64 and API 35, builds `build/Android/Citygame.apk`, and the workflow verifies and uploads the APK artifact.

## Validation boundaries

- Node repository checks do not prove that Unity compiles.
- A successful Unity Android workflow proves that the CI build completed; it does not prove gameplay quality or physical-device compatibility.
- Final acceptance still requires installing and testing the APK on a supported Android device.
