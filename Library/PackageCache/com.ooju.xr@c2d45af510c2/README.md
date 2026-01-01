# OOJU Unity XR Setup

## Overview
OOJU Unity XR Setup is a comprehensive Unity Editor extension package that streamlines XR development workflow. This package provides essential tools for setting up and configuring VR and Mixed Reality projects in Unity, with a focus on ease of use and rapid development.

## Key Features

- **Project Setup**
  - Automatic XR Plugin Management installation
  - Android build target configuration
  - API Level management
  - Step-by-step XR setup guide
  - Project validation and error checking

- **Scene Setup**
  - One-click VR scene setup with camera and hand tracking
  - Mixed Reality (MR) scene setup with passthrough and real hands
  - Automatic prefab instantiation and configuration
  - Camera and tracking system setup
  - Scene validation and optimization

- **Skybox Management**
  - Preset HDRi skyboxes (Indoor, Outdoor, Sky, City)
  - Custom HDRi skybox support
  - Automatic material creation and configuration
  - Real-time skybox preview
  - Easy skybox switching and customization

## Installation

1. **Package Manager Installation**
   - Open Unity Package Manager
   - Click the '+' button
   - Select "Add package from git URL"
   - Enter: `https://github.com/Unewverse/ooju-unity-xr.git`

2. **Manual Installation**
   - Download the package
   - Copy the `OOJUXR` folder into your project's `Assets` directory
   - Ensure all dependencies are installed

## Dependencies
- Unity 2020.3 or later
- Android Build Support
- XR Plugin Management package
- OpenXR Plugin (automatically installed through XR Plugin Management)

## Getting Started

1. **Project Setup**
   - Open the OOJU XR Setup window (OOJU > XR Setup)
   - Click "Check XR Dependencies" to install required packages
   - Click "Set Build Settings for XR" to configure Android build settings
   - Follow the XR Setup Guide for additional configuration

2. **Scene Configuration**
   - Open your scene
   - In the OOJU XR Setup window:
     - Click "Set VR Scene" for VR setup
     - Click "Set MR Scene" for Mixed Reality setup
   - Verify camera and tracking setup
   - Test in Play mode

3. **Skybox Setup**
   - In the OOJU XR Setup window, go to the Skybox Setup section
   - Select a preset skybox or choose "Custom"
   - For custom skybox:
     - Click "Apply"
     - Select your HDRi file (.hdr or .exr)
     - The skybox will be automatically configured

## Advanced Usage

### Custom Settings
Settings can be configured through the OOJUXRSettings asset:

- **Skybox Settings**
  - Default skybox type
  - Custom skybox directory
  - Material configuration

- **XR Settings**
  - Minimum Android API Level
  - Target Android API Level
  - Build configuration

- **UI Settings**
  - Button dimensions
  - Spacing values
  - Layout customization

### Scene Optimization
1. **Performance**
   - Monitor XR performance metrics
   - Optimize skybox resolution
   - Balance quality and performance

2. **Setup Best Practices**
   - Test in both VR and MR modes
   - Verify hand tracking functionality
   - Check camera positioning

## Best Practices

1. **Project Organization**
   - Keep XR-specific assets in dedicated folders
   - Maintain clear naming conventions
   - Document custom configurations

2. **Scene Setup**
   - Test in both VR and MR modes
   - Verify hand tracking functionality
   - Check camera positioning

3. **Skybox Usage**
   - Choose appropriate HDRi resolution
   - Test skybox in different lighting conditions
   - Optimize for performance

## Troubleshooting

- **XR Plugin Issues**
  - Verify XR Plugin Management installation
  - Check OpenXR configuration
  - Validate project settings

- **Build Problems**
  - Ensure correct Android API Level
  - Verify build target settings
  - Check package dependencies

- **Skybox Issues**
  - Verify HDRi file format
  - Check material configuration
  - Validate texture import settings

## Version History

- 1.0.0: Initial Release
  - Basic XR setup functionality
  - Scene configuration tools
  - Skybox management system
  - ScriptableObject-based settings
  - Improved UI customization
  - Enhanced error handling
  - Comprehensive documentation

