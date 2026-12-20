# Bookshelf for Fedora K3s

Run `images/bookshelf/build.sh` from a Linux x86-64 host with .NET 10, Node,
npm, Git and Podman. The build checks out
[Bookshelf 3ac41f7](https://github.com/pennydreadful/bookshelf/tree/3ac41f7e31427684a37138e8e539b7e6c7b73869)
and applies homelab.patch. The patch ports the homelab Readarr changes
through a9ac4460d, including native S3 keys, browser and service OAuth,
media settings, the metadata base URL and the Alpine runtime. The existing
Readarr API paths and environment names preserve the Ombi integration.
The Hardcover grant belongs to the separate metadata process.

Keep this patch and the pinned upstream source with the GPL image.
See the [private deployment](../../docs/library-private.md) for database
isolation and a local smoke test.
