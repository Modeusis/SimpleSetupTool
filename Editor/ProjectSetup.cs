using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using static System.IO.Path;
using static UnityEditor.AssetDatabase;

namespace Editor
{
    public static class ProjectSetup
    {
        [MenuItem("Tools/Setup/Import Essential Packages")]
        private static void InstallBasePackages()
        {
            Packages.InstallPackages(new[]
            {
                "com.unity.addressables",
                "com.unity.cinemachine",
                "git+https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask",
            });
        }
        
        [MenuItem("Tools/Setup/Import Essential Assets")]
        private static void InstallBaseAssets()
        {
            Assets.ImportAsset("PrimeTween High-Performance Animations and Sequences.unitypackage", "Kyrylo Kuzyk/Editor ExtensionsAnimation");
            Assets.ImportAsset("Selection History.unitypackage", "Staggart Creations/Editor ExtensionsUtilities");
            Assets.ImportAsset("Audio Preview Tool.unitypackage", "Warped Imagination/Editor ExtensionsAudio");
            Assets.ImportAsset("Better Hierarchy.unitypackage", "Toaster Head/Editor ExtensionsUtilities");
            
            Debug.Log("Asset installation requests sent. Check console for errors if files were not found.");
        }

        [MenuItem("Tools/Setup/Create Base folders")]
        public static void CreateFolders()
        {
            Folders.Create("_Project", "Animation", "Art", "Materials", "Prefabs", "Scripts/Tests",
                "Scripts/Tests/Editor", "Scripts/Tests/Runtime");
            Refresh();
            
            Folders.Move("_Project", "Scenes");
            Folders.Move("_Project", "Settings");
            Folders.Delete("TutorialInfo");
            Refresh();

            MoveAsset("Assets/InputSystem_Actions.inputactions", "Assets/_Project/Settings/InputSystem_Actions.inputactions");

            DeleteAsset("Assets/Readme.asset");
            Refresh();
        }
        
        private static class Assets
        {
            public static void ImportAsset(string asset, string folder)
            {
                var basePath = System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var assetsFolder = Combine(basePath, "Unity/Asset Store-5.x");

                ImportPackage(Combine(assetsFolder, folder, asset), false);
            }
        }

        private static class Packages
        {
            private static AddRequest _request;
            private static Queue<string> _packagesToInstall = new Queue<string>();

            private static async void StartNextPackageInstallation()
            {
                _request = Client.Add(_packagesToInstall.Dequeue());

                while (!_request.IsCompleted) await Task.Delay(10);

                switch (_request.Status)
                {
                    case StatusCode.Success:
                        Debug.Log("Installed: " + _request.Result.packageId);
                        break;
                    case >= StatusCode.Failure:
                        Debug.LogError(_request.Error.message);
                        break;
                }

                if (_packagesToInstall.Count <= 0)
                    return;
                
                await Task.Delay(1000);
                StartNextPackageInstallation();
            }

            public static void InstallPackages(string[] packages)
            {
                foreach (var package in packages)
                {
                    _packagesToInstall.Enqueue(package);
                }

                if (_packagesToInstall.Count > 0)
                {
                    StartNextPackageInstallation();
                }
            }
        }

        private static class Folders
        {
            public static void Delete(string folderName)
            {
                var pathToDelete = $"Assets/{folderName}";

                if (IsValidFolder(pathToDelete))
                {
                    DeleteAsset(pathToDelete);
                }
            }
            
            public static void Move(string newParent, string folderName)
            {
                var sourcePath = $"Assets/{folderName}";
                
                if (!IsValidFolder(sourcePath))
                    return;
                
                var destinationPath = $"Assets/{newParent}/{folderName}";
                var error = MoveAsset(sourcePath, destinationPath);

                if (string.IsNullOrEmpty(error))
                    return;
                
                Debug.LogError($"Failed to move {folderName}: {error}");
            }
            
            public static void Create(string root, params string[] folders)
            {
                var fullPath = Combine(Application.dataPath, root);
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                }

                foreach (var folder in folders)
                {
                    CreateSubFolders(fullPath, folder);
                }
            }
            
            private static void CreateSubFolders(string rootPath, string folderHierarchy)
            {
                var folders = folderHierarchy.Split('/');
                var currentPath = rootPath;

                foreach (var folder in folders)
                {
                    currentPath = Combine(currentPath, folder);
                    if (!Directory.Exists(currentPath))
                    {
                        Directory.CreateDirectory(currentPath);
                    }
                }
            }
        }
    }
}