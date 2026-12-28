# Asu's Riivolution ISO Builder
A tool to patch Nintendo Wii ISO files using Riivolution XML files.

# Support
Please do NOT send me messages for support. If a mod doesn't work, it likely won't even with all my will put into it.

Mods that use code hacks are known to cause issues with USB Loaders, and on Dolphin if any Gecko code is enabled.

# Usage

## Windows
RiivolutionIsoBuilder.exe [options]

RiivolutionIsoBuilder.exe

## Linux / MacOS
RiivolutionIsoBuilder [options]

RiivolutionIsoBuilder

(Note: In the 2nd and 3rd cases, you will be asked for the file paths.)

# Options
--input-rom               -\> Sets the input rom file to the given filepath (Only .wbfs and .iso are supported)

--input-xml               -\> Sets the input Riivolution patch xml file to the given filepath

--output                  -\> Sets the output rom file to the given filepath (Only .wbfs and .iso are supported)

--silent                  -\> Prevents from displaying any console outputs apart from the necessary ones

--always-single-choice    -\> Enables by default any option that has only one choice

--never-single-choice     -\> Disable by default any option that has only one choice

--title-id \<TitleID\>    -\> Changes the TitleID of the output rom; Replace with dots the characters that should be kept

--game-name \<Game name\> -\> Changes the TitleID of the output rom; Replace with dots the characters that should be kept

--keep-extracted-iso      -\> Prevents the extractedISO folder from being deleted after the end of the process

--ignore-warnings         -\> If the builder hits any warning, it'll be ignored and building will proceed [USE IF YOU KNOW WHAT YOU ARE DOING]

--ignore-errors           -\> If the builder hits any error or warning, it'll be ignored and building will proceed [USE IF YOU KNOW WHAT YOU ARE DOING]
