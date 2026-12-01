#!/bin/zsh
echo 'open System; open System.Reflection; let an = AssemblyName.GetAssemblyName("ListLib/ListLib/bin/Debug/net9.0/ListLib.dll") in printfn "FullName: %s\nPublicKeyToken: %s" an.FullName (BitConverter.ToString(an.GetPublicKeyToken()));; #quit;;' | dotnet fsi --quiet
