# First run bash homelab-scim/bookshelf/build.sh localhost/homelab/bookshelf:3ac41f7-2 and transfer the image into your builder.
# Build with docker build -f homelab-scim/Dockerfile homelab-scim
FROM alpine:3.23 AS cpp
RUN apk add --no-cache g++ curl bash ca-certificates
WORKDIR /src
COPY compile.sh model.cpp listener.cpp test.cpp ./
RUN bash compile.sh /out
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS loader
COPY hook /src
RUN dotnet build /src/MediaDirectory.csproj -c Release -o /out
FROM localhost/homelab/bookshelf:3ac41f7-2
COPY --from=cpp /out/directory.so /opt/scim/directory.so
COPY --from=loader /out/MediaDirectory.dll /opt/scim/MediaDirectory.dll
ENV DOTNET_STARTUP_HOOKS=/opt/scim/MediaDirectory.dll
