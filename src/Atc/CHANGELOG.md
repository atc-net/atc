# Changelog

## [4.7.0](https://github.com/atc-net/atc/compare/Atc@v4.6.0...Atc@v4.7.0) (2026-12-27)


### New features

* **atc:** add GetWeekYear to get the ISO 8601 year of a week ([ee46b26](https://github.com/atc-net/atc/commit/ee46b26cb92c9dfec67b5a98b06fa306e3ae83a9))


### Bug fixes

* **atc:** return ISO 8601 week numbers for every culture ([cff63ae](https://github.com/atc-net/atc/commit/cff63aefd5751fc4df027a7af2fff8c3d6b84852)), closes [#386](https://github.com/atc-net/atc/issues/386)
* **atc:** update System.Text.Json to 10.0.16 to fix known vulnerabilities ([955ac38](https://github.com/atc-net/atc/commit/955ac386eac29f1d107a34b74213418cbdaa7650))

## [4.6.0](https://github.com/atc-net/atc/compare/Atc@v4.5.0...Atc@v4.6.0) (2026-12-08)


### New features

* **atc:** add EnumHelper.GetWireValueDifferences ([d87a909](https://github.com/atc-net/atc/commit/d87a909a6e33ac421e224eedca928d493376ba24))
* **atc:** add string.ToEnumByWireValueOrDefault and TryParseEnumByWireValue ([7bc3f60](https://github.com/atc-net/atc/commit/7bc3f60dbff6731772835dca983c4175df9440a2))
* **atc:** add string.TryParseEnumByName that tells a non-name apart from the default member ([5b33a59](https://github.com/atc-net/atc/commit/5b33a59ecc4ee9a4ae6af94f448a417e0eb0f695))
* **atc:** compare a list of values with an enum in EnumHelper.GetNameDifferences ([2af5e4f](https://github.com/atc-net/atc/commit/2af5e4fa15067ca5b1e29ffbcc0fa0b6d3c478fa))
* **atc:** ignore case in Enum&lt;T&gt;.TryGetEnumValue for an enum value, as MapTo does ([ffa290f](https://github.com/atc-net/atc/commit/ffa290fb61a92b4730c10db8571b00a1b94cea76))
* **atc:** infer the target type of MapTo from its default value ([6433812](https://github.com/atc-net/atc/commit/643381291d0933d8b9cc51a16752cb19a7638885))
* **atc:** let every enum name helper require an exact match with ignoreCase: false ([0e4b0a5](https://github.com/atc-net/atc/commit/0e4b0a5687242fe10638f899b1ccad786b9ec294))


### Bug fixes

* **atc:** resolve enum names that differ only in case the same way in every name helper ([18cc2e9](https://github.com/atc-net/atc/commit/18cc2e98edb7b054b59d10940177c2b6d7aeadd9))
* **atc:** stop Enum&lt;T&gt;.TryGetEnumValue matching undefined enum values by their number ([a541776](https://github.com/atc-net/atc/commit/a54177603477e3fc4093ec836104f1565e1baecc))

## [4.5.0](https://github.com/atc-net/atc/compare/Atc@v4.4.0...Atc@v4.5.0) (2026-12-08)


### New features

* **atc:** add string.ToEnumByNameOrDefault that accepts enum names only ([3917845](https://github.com/atc-net/atc/commit/3917845e65ca40b3f71c702fa5d3deed41de6c83))


### Bug fixes

* **atc:** return the default from ToEnumOrDefault for a comma list on a non-Flags enum ([2d778e6](https://github.com/atc-net/atc/commit/2d778e6ec6df3b314971b358f8102b833ee63355))
* **atc:** stop MapTo and TryMapTo matching undefined enum values by their number ([52d4712](https://github.com/atc-net/atc/commit/52d47129b0f3c9fb93d999703784b66269fa22da))

## [4.4.0](https://github.com/atc-net/atc/compare/Atc@v4.3.0...Atc@v4.4.0) (2026-12-08)


### New features

* **atc:** add TimeZoneInfo StartOfDay(DateOnly) and StartOfMonth(year, month) ([0fd2f8a](https://github.com/atc-net/atc/commit/0fd2f8a842a540dcd8d768b7931efe5e69ed49d7))


### Bug fixes

* **atc:** resolve local times correctly with Linux and macOS time zone data ([32cecf2](https://github.com/atc-net/atc/commit/32cecf2e25619a090c9a7901005d2821615a5b78))

## [4.3.0](https://github.com/atc-net/atc/compare/Atc@v4.2.0...Atc@v4.3.0) (2026-12-03)


### New features

* **atc:** add BooleanExpressionEvaluator ([760f346](https://github.com/atc-net/atc/commit/760f34643505595d7c00912db66887219674750b))
* **atc:** add DateTimeOffset.ToTimeZone ([6f14b48](https://github.com/atc-net/atc/commit/6f14b482ddad7035edde9bd1f306be2d536b9146))
* **atc:** add DirectoryInfo.ApplyRetention ([e9900b3](https://github.com/atc-net/atc/commit/e9900b31334548f7fff81a9c628f7a21db2d7ba7))
* **atc:** add download, zip extraction and stream copy with progress, and process lookup ([53c68c6](https://github.com/atc-net/atc/commit/53c68c624730ce3d28364fbbebc34094a0cfc847))
* **atc:** add EnumHelper.GetNameDifferences to check that two enums have the same names ([9be826b](https://github.com/atc-net/atc/commit/9be826bb6d14d6e680e5d6b8128e0f75cd78ee56))
* **atc:** add exception, paging, string, URI, resource and lock helpers ([ce4c2af](https://github.com/atc-net/atc/commit/ce4c2afc484f70384d34969098e1cf28e1bccf31))
* **atc:** add histogram duration scope and Activity error helpers ([edf8bb8](https://github.com/atc-net/atc/commit/edf8bb8823b34cc8d09995279b20a4e773a5b515))
* **atc:** add HMAC signatures, SHA-256 hashing and self-signed certificates ([f08881d](https://github.com/atc-net/atc/commit/f08881de47570738e5256d375d0c24a689978baa))
* **atc:** add IP address classification, date range validation and search filter parsing ([27e4c0b](https://github.com/atc-net/atc/commit/27e4c0b6d641a9110d9ef9dc97d2ba27e385d9d8))
* **atc:** add IsEquivalentTo and GetChangedPropertyNames ([8503b49](https://github.com/atc-net/atc/commit/8503b49fe5df0f2c0110f8d66f81c7d952715203))
* **atc:** add Iso8601Duration and DateTimeOffset.Add for ISO 8601 durations ([d39eb82](https://github.com/atc-net/atc/commit/d39eb829c950c7030a78b5a48b96608964370f39))
* **atc:** add MapViaJson, raw JSON string converter and file logger ([48c275c](https://github.com/atc-net/atc/commit/48c275c51e85f9c877623044cf2c03898c678da6))
* **atc:** add PollingHelper, RetryDelaySchedule and RefreshingSnapshot ([2c70c19](https://github.com/atc-net/atc/commit/2c70c19363bf43bd60e0cd0ba02f6fd8a5224317))
* **atc:** add time-zone-aware calendar and time-bucket helpers ([1d012eb](https://github.com/atc-net/atc/commit/1d012eb97c522ff25067ca0708fc0dcdf697db9e))
* **atc:** map a collection of enum values to another enum type ([427bba7](https://github.com/atc-net/atc/commit/427bba7d7265346cc7b5b933169a90622e74a23e))


### Bug fixes

* **atc:** classify transient network errors by status code, request error and TLS failure ([64cad75](https://github.com/atc-net/atc/commit/64cad752c254b496be2171ff349fa72a5ec9d648))
* **atc:** compare public fields and tolerate throwing getters in IsEquivalentTo ([45dc5e8](https://github.com/atc-net/atc/commit/45dc5e882ebbe2dcd8a307d6135609117e0d559d))
* **atc:** keep the previous folder when zip extraction fails ([fe59abf](https://github.com/atc-net/atc/commit/fe59abfe307ac7b0c268395b41175cd6adea79c9))
* **atc:** leave key encipherment out of ECDSA self-signed certificates ([df083d2](https://github.com/atc-net/atc/commit/df083d203d7abe813aae4450be5ee95316f30fda))
* **atc:** match only long file names in ApplyRetention on .NET Framework ([465d6ee](https://github.com/atc-net/atc/commit/465d6ee000cacd5994a5d75b7fba037bbc8f1332))
* **atc:** read the short oid claim in GetIdentity and add GetObjectId ([94d55cd](https://github.com/atc-net/atc/commit/94d55cd56bfa0b8f66a72e46da5fc312eb33b7b9))
* **atc:** stop AsyncEnumerableFactory.FromTask waiting after cancellation ([6cd006b](https://github.com/atc-net/atc/commit/6cd006ba4075e4475c09bd4b2649762c9a88825e))
* **atc:** stop RefreshingSnapshot reporting a failed reload when disposed ([3597a73](https://github.com/atc-net/atc/commit/3597a73f87d918a68b6793d1110f10e687e31d2d))
* **atc:** stop TimeBucketHelper.GetBucketSize overflowing for the longest windows ([22c5543](https://github.com/atc-net/atc/commit/22c55439c8923e054375b3023ef9843985f92ac5))
* **atc:** treat multicast, broadcast and reserved addresses as not remote ([eb49080](https://github.com/atc-net/atc/commit/eb490809c8c9e986b7d25dc1aa57110e460495da))

## [4.2.0](https://github.com/atc-net/atc/compare/Atc@v4.1.0...Atc@v4.2.0) (2026-11-28)


### New features

* **atc:** add geometry helpers for 2D and 3D plans ([1886cda](https://github.com/atc-net/atc/commit/1886cda0cf25427e4a7348c0a3f4e72d60bdff76))
* **atc:** add length units and a length formatter ([782f4e3](https://github.com/atc-net/atc/commit/782f4e369386a0fecea06ff7fc311963e5a33174))


### Bug fixes

* **atc:** normalize angles in EnsureDegreesAreBetween0And360 without recursion ([28bb011](https://github.com/atc-net/atc/commit/28bb011a1ca8bca1a38576385649d439673c7c3a))
* **atc:** resolve findings from the updated analyzers ([3dff324](https://github.com/atc-net/atc/commit/3dff324c64882bd9e8a7dc3f421526a847889f8e))

## [4.1.0](https://github.com/atc-net/atc/compare/Atc@v4.0.0...Atc@v4.1.0) (2026-11-09)


### New features

* **atc:** add AsyncEnumerableFactory.FromException ([dc56c33](https://github.com/atc-net/atc/commit/dc56c3324b5b51c89196ff47d9838f3fb8634d8f))
* **atc:** add CSharpKeywordHelper and UniqueNameHelper ([be9f19f](https://github.com/atc-net/atc/commit/be9f19ff102cb5407c1ed120dd328596e27f2556))
* **atc:** add display name, username, email and app id claims helpers ([2805f14](https://github.com/atc-net/atc/commit/2805f14f9ce4957e26e97bbf396791212fbe4c22))
* **atc:** add FileHelper.WriteAllTextIfChanged ([800ee5e](https://github.com/atc-net/atc/commit/800ee5e3c4c06fbb14b12ffcd52dafc606efde40))
* **atc:** add FileSystemTransaction ([e128274](https://github.com/atc-net/atc/commit/e128274106201d9db7a944a4fd93bd94d2d4f97a))
* **atc:** add GlobHelper ([f169328](https://github.com/atc-net/atc/commit/f1693283c150ef8613d1e6cff967c903c524e9b0))
* **atc:** add GuidHelper.CreateDeterministic ([41e1afa](https://github.com/atc-net/atc/commit/41e1afae572d396e73396c28a82789b93f718e8a))
* **atc:** add HttpStatusCode.ToEnumName ([686e74b](https://github.com/atc-net/atc/commit/686e74b23402340b5dd9d36d660ca791a313a42b))
* **atc:** add JsonSerializerOptions.CopyTo ([8faf07d](https://github.com/atc-net/atc/commit/8faf07da6e2f30fcfd5648ba576c4185bf3c52b7))
* **atc:** add NugetFeedClient ([a08d6c8](https://github.com/atc-net/atc/commit/a08d6c8ed2ff1b2f6fcd7015249d168291a718d1))
* **atc:** add SearchQueryHelper for parsing free-text searches ([5eb3c8b](https://github.com/atc-net/atc/commit/5eb3c8bf3bde51fce62c248c296ea34c3315fd70))
* **atc:** add SplitIntoWords, ToCasingStyle and InvariantCasingHelper ([63d75f7](https://github.com/atc-net/atc/commit/63d75f7a87169588f095f75ddc5152ded92b5774))
* **atc:** add string.ToEnumOrDefault ([303acfa](https://github.com/atc-net/atc/commit/303acfa032c74d879769c691bc89f8a9b8507139))
* **atc:** add TrimToNull string extension ([3006bdc](https://github.com/atc-net/atc/commit/3006bdc08bb35238dc3f6851e40ad25677765ecb))
* **atc:** run tools without hanging and find executables on PATH ([b95dc22](https://github.com/atc-net/atc/commit/b95dc22d61ba8de5bf9e94a781b8e64955bc65f9))
* **atc:** support JsonStringEnumMemberName and lenient nullable enums ([2f472e5](https://github.com/atc-net/atc/commit/2f472e52027b3ad4476a6c978fd6524518d6b3bf))

## [4.0.0](https://github.com/atc-net/atc/compare/Atc@v3.0.186...Atc@v4.0.0) (2026-10-19)


### ⚠ BREAKING CHANGES

* **tfm:** remove net9.0 target framework support

### New features

* **tfm:** remove net9.0 target framework support ([95ac125](https://github.com/atc-net/atc/commit/95ac125da98b05130b673e1b4929a400c696201f))


### Bug fixes

* add short, byte, Half, DateOnly, TimeOnly and TimeSpan to CSharpTypeHelper value types ([60e36b7](https://github.com/atc-net/atc/commit/60e36b7c678b1c92f9a39580493e8c52dab7b786))
* reject non-strict notations in IsIPv4Address, IsIPv6Address and IPAddressAttribute ([ff191db](https://github.com/atc-net/atc/commit/ff191db323bbe2103a143b007db3f9d77898bc07))
* resolve analyzer warnings from updated analyzers ([398ef11](https://github.com/atc-net/atc/commit/398ef1132976b8560e687b54d8606ce9721f2eb4))
* use the default timeout of 30 seconds in ProcessHelper.ExecutePrompt instead of 1 second ([f43913e](https://github.com/atc-net/atc/commit/f43913e4537f0e9b6f68c3c6f6de72023f559587))
