FROM mcr.microsoft.com/dotnet/sdk:6.0

# 1. 环境准备
ARG USERNAME=vscode
RUN groupadd --gid 1000 $USERNAME \
    && useradd --uid 1000 --gid 1000 -m $USERNAME \
    && apt-get update \
    && apt-get install -y sudo curl git procps \
    && echo $USERNAME ALL=\(root\) NOPASSWD:ALL > /etc/sudoers.d/$USERNAME

# 2. 安装 Node.js
RUN curl -fsSL https://deb.nodesource.com/setup_20.x | bash - \
    && apt-get install -y nodejs build-essential

# 3. 预装工具 (注意：创建 npm 全局目录并赋权)
RUN mkdir -p /home/vscode/.npm-global \
    && chown -R vscode:vscode /home/vscode/.npm-global

USER vscode

RUN npm config set prefix /home/vscode/.npm-global
    
# 环境变量配置
ENV PATH="${PATH}:/home/vscode/.dotnet/tools:/home/vscode/.npm-global/bin"

# 明确工作目录
WORKDIR /workspaces