global using System.Collections;
global using System.Collections.Concurrent;
#if NET9_0_OR_GREATER
global using System.Collections.Frozen;
#endif
global using System.ComponentModel;
global using System.ComponentModel.DataAnnotations;
global using System.Data;
global using System.Diagnostics;
global using System.Diagnostics.CodeAnalysis;
#if NET
global using System.Diagnostics.Metrics;
#endif
global using System.Globalization;
global using System.IO.Compression;
global using System.Net;
global using System.Net.Http;
global using System.Net.NetworkInformation;
global using System.Net.Sockets;
global using System.Reflection;
global using System.Resources;
global using System.Runtime.CompilerServices;
global using System.Runtime.InteropServices;
global using System.Runtime.Serialization;
global using System.Runtime.Versioning;
global using System.Security.Cryptography;
#if NET
global using System.Security.Cryptography.X509Certificates;
#endif
global using System.Text;
global using System.Text.Json;
global using System.Text.Json.Nodes;
global using System.Text.Json.Serialization;
global using System.Text.RegularExpressions;
global using System.Web;
global using System.Xml;
global using System.Xml.Linq;
global using System.Xml.XPath;

global using Atc;
global using Atc.Data;
global using Atc.Data.Models;
#if NET
global using Atc.Diagnostics;
#endif
global using Atc.Helpers;
global using Atc.Resources;
global using Atc.Serialization;
global using Atc.Serialization.JsonConverters;
global using Atc.Structs;
global using Atc.Units.DigitalInformation;

global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;