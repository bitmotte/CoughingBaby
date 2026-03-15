firstattempt=true
userpath=""

currentdir=$(pwd)

rm ${currentdir}/resources/baby.bundle

echo "finding bundle. . ."

userpath="../CoughingBabyBundle/"
currentdir=$(pwd)

cd ${userpath}Library/com.unity.addressables/aa/Windows/StandaloneWindows64/

bundle=$(find . -maxdepth 1 -name "*defaultlocalgroup*")
bundle=${bundle#./}

cd ${currentdir}

echo "copying bundle to project resources"
cp "${userpath}Library/com.unity.addressables/aa/Windows/StandaloneWindows64/${bundle}" "./resources/baby.bundle"
echo "done! ! !"
