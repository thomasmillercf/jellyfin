export JELLYFIN_HOME=${JELLYFIN_HOME:-$HOME/dev/jellyfin}
export DOTNET_ROOT=$HOME/.dotnet10
export ANDROID_HOME=${ANDROID_HOME:-$HOME/Android/Sdk}
export XDG_RUNTIME_DIR=${XDG_RUNTIME_DIR:-/run/user/$(id -u)}
export PATH=$DOTNET_ROOT:$HOME/.local/node24/bin:$ANDROID_HOME/platform-tools:$ANDROID_HOME/emulator:$PATH
[[ -d $HOME/.local/jdk21 ]] && export JAVA_HOME=$HOME/.local/jdk21 PATH=$HOME/.local/jdk21/bin:$PATH
true
