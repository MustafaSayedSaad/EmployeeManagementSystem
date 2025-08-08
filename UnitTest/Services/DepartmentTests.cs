//namespace UnitTest.Services;

//public class SLAServiceTests : UnitTestService
//{
//    private readonly ISLABasicInfoRepository _mockRepository;
//    private readonly IBusinessScheduleRepository _mockBusinessScheduleRepository;
//    private readonly ISubTicketStatusRepository _mockSubTicketStatusRepository;
//    private readonly ITagRepository _mockTagRepository;
//    private readonly ITicketTypeRepository _mockTicketTypepository;
//    private readonly IGroupRepository _mockGroupRepository;

//    private readonly ISLALogRepository _mockSLALogRepository;
//    private readonly ISLAVersionRepository _mockSLAVersionRepository;
//    private readonly ISLAConditionRepository _mockSLAConditionRepository;
//    private readonly ISLAPriorityConfigurationRepository _mockSLAPriorityConfigurationRepository;
//    private readonly ISLAStatusConfigurationRepository _mockSLAStatusConfigurationRepository;
//    private readonly ISLATimeConfigurationRepository _mockSLATimeConfigurationRepository;
//    private readonly ISLAEscalationRepository _mockSLAEscalationRepository;
//    private readonly ISLAEscalationActionRepository _mockSLAEscalationActionRepository;
//    private readonly IUserRepository _mockUserRepository;




//    private readonly SLAService _service;

//    public SLAServiceTests()
//    {
//        _mockRepository = Substitute.For<ISLABasicInfoRepository>();
//        _mockBusinessScheduleRepository = Substitute.For<IBusinessScheduleRepository>();
//        _mockSubTicketStatusRepository = Substitute.For<ISubTicketStatusRepository>();
//        _mockTagRepository = Substitute.For<ITagRepository>();
//        _mockTicketTypepository = Substitute.For<ITicketTypeRepository>();
//        _mockGroupRepository = Substitute.For<IGroupRepository>();

//        _mockSLALogRepository = Substitute.For<ISLALogRepository>();
//        _mockSLAVersionRepository = Substitute.For<ISLAVersionRepository>();
//        _mockSLAConditionRepository = Substitute.For<ISLAConditionRepository>();
//        _mockSLAPriorityConfigurationRepository = Substitute.For<ISLAPriorityConfigurationRepository>();
//        _mockSLAStatusConfigurationRepository = Substitute.For<ISLAStatusConfigurationRepository>();
//        _mockSLATimeConfigurationRepository = Substitute.For<ISLATimeConfigurationRepository>();
//        _mockSLAEscalationRepository = Substitute.For<ISLAEscalationRepository>();
//        _mockSLAEscalationActionRepository = Substitute.For<ISLAEscalationActionRepository>();
//        _mockUserRepository = Substitute.For<IUserRepository>();


//        _service = new SLAService(
//            _mockRepository,
//            _mockBusinessScheduleRepository,
//            _mockSubTicketStatusRepository,
//            _mockTagRepository,
//            _mockTicketTypepository,
//            _mockGroupRepository,

//            _mockSLALogRepository,
//            _mockSLAVersionRepository,
//            _mockSLAConditionRepository,
//            _mockSLAPriorityConfigurationRepository,
//            _mockSLAStatusConfigurationRepository,
//            _mockSLATimeConfigurationRepository,
//            _mockSLAEscalationRepository,
//            _mockSLAEscalationActionRepository,
//            _mockUserRepository
//        );
//    }

//    #region Create cycle tests

//    #region Annotations

//    //Check if prop is null
//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleArIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }


//    //Check if prop is empty
//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleArIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.BusinessScheduleId = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.BusinessScheduleId);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenPrioritiesIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Priorities = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Priorities);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenStatusesIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Statuses = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Statuses);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenConditionsIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.Conditions = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Conditions);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }


//    //Check other
//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenTitleEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenDescriptionArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.DescriptionAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.DescriptionAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenDescriptionEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.DescriptionEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.DescriptionEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenDescriptionArIsMaxLengthGreaterThan250()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateBasicInfoDto();
//    //    model.DescriptionAr = new string('a', 251);

//    //    // Act
//    //    var (exception, displayName) = await GetAnnotationExceptionAsync(model, new RangeAttribute(), model.DescriptionAr);

//    //    // Assert
//    //    Assert.Equal(EnglishMessages.OutOfRange(displayName, 0, 251), exception.Message, true);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenDescriptionEnIsMaxLengthGreaterThan250()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateBasicInfoDto();
//    //    model.DescriptionEn = new string('a', 251);

//    //    // Act
//    //    var (exception, displayName) = await GetAnnotationExceptionAsync(model, new RangeAttribute(), model.DescriptionEn);

//    //    // Assert
//    //    Assert.Equal(EnglishMessages.OutOfRange(displayName, 0, 251), exception.Message, true);
//    //}

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenHourTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.HourType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.HourType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenBasicInfoIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.BasicInfo = null;
//        _mockLocalizer["SLABasicDataRequired"].Returns(new LocalizedString("", ""));

//        // Act Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//        Assert.Equal(_mockLocalizer["SLABasicDataRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATitleExist()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        _mockLocalizer["SLATitleExist"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATitleExist"], exception.Message);
//    }

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleNotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).ReturnsNull();

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeConfigRequired()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.TimeConfigurations = null;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeConfigRequired"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeConfigRequired"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAPriorityInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAPriorityInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    _mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync([.. model.TimeConfigurations.Priorities.Select(p => p.PriorityId)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAPriorityInvalidValue"], exception.Message);
//    //}

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForDays()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = -1;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    }

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForHour()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = -1;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForMinute()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = -1;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    //}

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForFirstResponseTime()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = null;

//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForResolutionTime()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.ResolutionTime;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Days = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Hours = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Minutes = null;

//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    }

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAResolutionTimeMustBeGreaterOrEqual()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = 3;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = 3;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = 3;

//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAStatusMappingInvalid()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();

//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAStatusMappingInvalid"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(([.. model.TimeConfigurations.Statuses.Select(s => s.SubStatusId)])).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAStatusMappingInvalid"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionTypeDuplicate()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "0"
//    //            },
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "1"
//    //            },

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionTypeDuplicate"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionTypeDuplicate"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionInvalidTicketType()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketType,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionInvalidTicketType"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockTicketTypepository.AreAllTicketTypesActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionInvalidTicketType"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAGroupInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketAssignedGroup,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAGroupInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockGroupRepository.AreAllGroupsActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    //Assert.Equal(_mockLocalizer["SLAGroupInvalidValue"], exception.Message);
//    //    Assert.Equal("SLAVersion group is invalid", exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLATagInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketTags,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATagInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockTagRepository.AreAllTagsActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATagInvalidValue"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionUnknownVariable()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionUnknownVariable"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionUnknownVariable"], exception.Message);
//    //}

//    #endregion

//    #endregion

//    #region Create esclation or reminder cycle tests

//    #region Annotations

//    //Check if prop is null
//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenNameIsNull()
//    {
//        // Arrange
//        var model = GetSeedEscalationOrReminderDto();
//        model.Name = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.Name);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check if prop is empty
//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenSLAIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateEsclationOrRemainderDto();
//        model.SLAId = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.SLAId);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenEscalationsOrRemindersIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateEsclationOrRemainderDto();
//        model.EscalationsOrReminders = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.EscalationsOrReminders);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenNameIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedEscalationOrReminderDto();
//        model.Name = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.Name);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenActionsIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedEscalationOrReminderDto();
//        model.Actions = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Actions);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check other
//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenConfigurationTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedEscalationOrReminderDto();
//        model.ConfigurationType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.ConfigurationType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenActionTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaEscalationActionDto();
//        model.ActionType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.ActionType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenContentIsNotValidAsJson()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaEscalationActionDto();
//        model.Content = "invalid json format";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new JsonValidatorAttribute(), model.Content);

//        // Assert
//        Assert.Equal(EnglishMessages.WrongJsonFormat(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    //[Fact]
//    //public async Task CreateEsclationOrReminderAsync_ShouldThrowNotFoundException_WhenSLANotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateEsclationOrRemainderDto();
//    //    _mockLocalizer["SLANotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).ReturnsNull();

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLANotFound"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenDuplicatedReassignActions()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateEsclationOrRemainderDto();
//    //    model.EscalationsOrReminders[0].Actions =
//    //    [
//    //        new CreateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        },
//    //        new CreateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        }
//    //    ];
//    //    _mockLocalizer["DuplicateReassignActionsNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["DuplicateReassignActionsNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task CreateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenCannotHaveBothReassigneeActions()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateEsclationOrRemainderDto();
//    //    model.EscalationsOrReminders[0].Actions =
//    //    [
//    //        new CreateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        },
//    //        new CreateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToGroup,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        }
//    //    ];
//    //    _mockLocalizer["CannotHaveBothReassigneeActions"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["CannotHaveBothReassigneeActions"], exception.Message);
//    //}

//    #endregion

//    #endregion

//    #region Update esclation or reminder cycle tests

//    #region Annotations

//    //Check if prop is null
//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenNameIsNull()
//    {
//        // Arrange
//        var model = GetSeedEscalationOrReminderDto();
//        model.Name = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.Name);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check if prop is empty
//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenSLAIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateEsclationOrRemainderDto();
//        model.SLAId = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.SLAId);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenEscalationsOrRemindersIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateEsclationOrRemainderDto();
//        model.EscalationsOrReminders = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.EscalationsOrReminders);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedEscalationsOrRemindersUpdateData();
//        model.Id = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.Id);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenNameIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedEscalationsOrRemindersUpdateData();
//        model.Name = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.Name);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenActionsIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedEscalationsOrRemindersUpdateData();
//        model.Actions = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Actions);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check other
//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenConfigurationTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedEscalationsOrRemindersUpdateData();
//        model.ConfigurationType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.ConfigurationType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenActionTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaEscalationActionDto();
//        model.ActionType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.ActionType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenContentIsNotValidAsJson()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaEscalationActionDto();
//        model.Content = "invalid json format";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new JsonValidatorAttribute(), model.Content);

//        // Assert
//        Assert.Equal(EnglishMessages.WrongJsonFormat(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    //[Fact]
//    //public async Task UpdateEsclationOrReminderAsync_ShouldThrowNotFoundException_WhenSLANotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateEsclationOrRemainderDto();
//    //    _mockLocalizer["SLANotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).ReturnsNull();

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLANotFound"], exception.Message);
//    //}

//    [Fact]
//    public async Task UpdateEsclationOrReminderAsync_ShouldThrowNotFoundException_WhenSLAEsclationOrReminderNotFound()
//    {
//        // Arrange
//        var model = GetSeedUpdateEsclationOrRemainderDto();
//        _mockLocalizer["SLAEsclationOrReminderNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());
//        _mockSLAEscalationRepository.GetByIdAsync(model.EscalationsOrReminders[0].Id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateEsclationOrReminderAsync(model));
//        Assert.Equal(_mockLocalizer["SLAEsclationOrReminderNotFound"], exception.Message);
//    }

//    //[Fact]
//    //public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenDuplicatedReassignActions()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateEsclationOrRemainderDto();
//    //    model.EscalationsOrReminders[0].Actions =
//    //    [
//    //        new UpdateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        },
//    //        new UpdateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        }
//    //    ];
//    //    _mockLocalizer["DuplicateReassignActionsNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());
//    //    _mockSLAEscalationRepository.GetByIdAsync(model.EscalationsOrReminders[0].Id).Returns(GetSeedSLAEscalation());

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["DuplicateReassignActionsNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateEsclationOrReminderAsync_ShouldThrowUserFriendlyException_WhenCannotHaveBothReassigneeActions()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateEsclationOrRemainderDto();
//    //    model.EscalationsOrReminders[0].Actions =
//    //    [
//    //        new UpdateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToUser,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        },
//    //        new UpdateSlaEscalationActionDto
//    //        {
//    //            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.ReassignToGroup,
//    //            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//    //        }
//    //    ];
//    //    _mockLocalizer["CannotHaveBothReassigneeActions"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());
//    //    _mockSLAEscalationRepository.GetByIdAsync(model.EscalationsOrReminders[0].Id).Returns(GetSeedSLAEscalation());

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["CannotHaveBothReassigneeActions"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateEsclationOrReminderAsync_ShouldThrowNotFoundException_WhenSLAEscalationActionNotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateEsclationOrRemainderDto();
//    //    var listOfSLAEscalationActions = GetSeedListOfSLAEscalationsActions();
//    //    listOfSLAEscalationActions[0].Id = model.EscalationsOrReminders[0].Id;
//    //    _mockLocalizer["SLAEscalationActionNotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.SLAId).Returns(GetSeedSLABasicInfo());
//    //    _mockSLAEscalationRepository.GetByIdAsync(model.EscalationsOrReminders[0].Id).Returns(GetSeedSLAEscalation());
//    //    _mockSLAEscalationActionRepository.GetBySLAEscalationIdAsync(model.EscalationsOrReminders[0].Id).Returns(listOfSLAEscalationActions);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateEsclationOrReminderAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAEscalationActionNotFound"], exception.Message);
//    //}

//    #endregion

//    #endregion

//    #region Update cycle tests

//    #region Annotations

//    //Check if prop is null
//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleArIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }


//    //Check if prop is empty
//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();
//        model.Id = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.Id);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleArIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleIdIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.BusinessScheduleId = Guid.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.BusinessScheduleId);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenPrioritiesIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Priorities = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Priorities);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenStatusesIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Statuses = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Statuses);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenConditionsIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateSlaDto();
//        model.Conditions = [];

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotEmptyListAttribute(), model.Conditions);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }


//    //Check other
//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenTitleEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.TitleEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenDescriptionArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.DescriptionAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.DescriptionAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenDescriptionEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.DescriptionEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.DescriptionEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenDescriptionArIsMaxLengthGreaterThan250()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateBasicInfoDto();
//    //    model.DescriptionAr = new string('a', 251);

//    //    // Act
//    //    var (exception, displayName) = await GetAnnotationExceptionAsync(model, new RangeAttribute(), model.DescriptionAr);

//    //    // Assert
//    //    Assert.Equal(EnglishMessages.OutOfRange(displayName, 0, 251), exception.Message, true);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenDescriptionEnIsMaxLengthGreaterThan250()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateBasicInfoDto();
//    //    model.DescriptionEn = new string('a', 251);

//    //    // Act
//    //    var (exception, displayName) = await GetAnnotationExceptionAsync(model, new RangeAttribute(), model.DescriptionEn);

//    //    // Assert
//    //    Assert.Equal(EnglishMessages.OutOfRange(displayName, 0, 251), exception.Message, true);
//    //}

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenHourTypeHasNotValue()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model.HourType = 0;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrDefaultAttribute(), model.HourType);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenBasicInfoIsNull()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();
//        model.BasicInfo = null;
//        _mockLocalizer["SLABasicDataRequired"].Returns(new LocalizedString("", ""));

//        // Act Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//        Assert.Equal(_mockLocalizer["SLABasicDataRequired"], exception.Message);
//    }

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATitleExist()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    _mockLocalizer["SLATitleExist"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATitleExist"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleNotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).ReturnsNull();

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    //}

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeConfigRequired()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();
//        model.TimeConfigurations = null;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeConfigRequired"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeConfigRequired"], exception.Message);
//    }

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAPriorityInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAPriorityInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync([.. model.TimeConfigurations.Priorities.Select(p => p.PriorityId)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAPriorityInvalidValue"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForDays()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = -1;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForHour()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = -1;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    //}

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForMinute()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = -1;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForFirstResponseTime()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = null;
//        model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = null;

//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    }

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForResolutionTime()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.ResolutionTime;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Days = null;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Hours = null;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[1].Minutes = null;

//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAResolutionTimeMustBeGreaterOrEqual()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Days = 3;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Hours = 3;
//    //    model.TimeConfigurations.Priorities[0].TimeConfigurations.ToList()[0].Minutes = 3;

//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"], exception.Message);
//    //}

//    [Fact]
//    public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAStatusMappingInvalid()
//    {
//        // Arrange
//        var model = GetSeedUpdateSlaDto();

//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLAStatusMappingInvalid"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//        ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//        _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(([.. model.TimeConfigurations.Statuses.Select(s => s.SubStatusId)])).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//        Assert.Equal(_mockLocalizer["SLAStatusMappingInvalid"], exception.Message);
//    }

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionTypeDuplicate()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "0"
//    //            },
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "1"
//    //            },

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionTypeDuplicate"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionTypeDuplicate"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionInvalidTicketType()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketType,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionInvalidTicketType"].Returns(new LocalizedString("", ""));

//    //    //// Act
//    //    //_mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    //_mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    ////_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    //_mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    //_mockTicketTypepository.AreAllTicketTypesActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionInvalidTicketType"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAGroupInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketAssignedGroup,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAGroupInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockGroupRepository.AreAllGroupsActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAGroupInvalidValue"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLATagInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketTags,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATagInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockTagRepository.AreAllTagsActiveAsync([.. model.Conditions.Select(c => c.Values)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATagInvalidValue"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLAConditionUnknownVariable()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAConditionUnknownVariable"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionUnknownVariable"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task UpdateAsync_ShouldThrowUserFriendlyException_WhenSLANotFound()
//    //{
//    //    // Arrange
//    //    var model = GetSeedUpdateSlaDto();
//    //    model.Conditions = [];
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLANotFound"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.BasicInfo.TitleAr, model.BasicInfo.TitleEn, model.Id).Returns(false);
//    //    _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BasicInfo.BusinessScheduleId).Returns(businessSchedule);
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//    //    _mockRepository.GetCurrentVersionByIdAsync(model.Id).ReturnsNull();

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLANotFound"], exception.Message);
//    //}

//    #endregion

//    #endregion

//    #region Delete cycle tests

//    #region Business

//    [Fact]
//    public async Task DeleteAsync_ShouldThrowUserFriendlyException_WhenSLANotFound()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        _mockLocalizer["SLANotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdAsync(id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.DeleteAsync(id));
//        Assert.Equal(_mockLocalizer["SLANotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task DeleteAsync_ShouldThrowUserFriendlyException_WhenSLAIsActive()
//    {
//        // Arrange
//        var slaId = Guid.NewGuid();

//        var sla = new SLABasicInfo
//        {
//            Id = slaId,
//            IsActive = true,
//            Versions = new List<SLAVersion>()
//        };

//        _mockRepository.GetAllVersionsByIdAsync(slaId)
//            .Returns(Task.FromResult<SLABasicInfo?>(sla));

//        _mockLocalizer["SLAActiveCannotBeDeleted"]
//            .Returns(new LocalizedString("SLAActiveCannotBeDeleted", "SLA is active and cannot be deleted."));

//        // Act & Assert
//        //var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.DeleteAsync(slaId));
//        //Assert.Equal("SLAVersion is active and cannot be deleted.", exception.Message);
//    }

//    #endregion

//    #endregion

//    #region ActivateDeactivate cycle tests

//    #region Business

//    [Fact]
//    public async Task ActivateDeactivateAsync_ShouldThrowUserFriendlyException_WhenSLANotFound()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        _mockLocalizer["SLANotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdAsync(id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ActivateDeactivateAsync(id));
//        Assert.Equal(_mockLocalizer["SLANotFound"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region ValidateBasicInfo cycle tests

//    #region Business

//    [Fact]
//    public async Task ValidateBasicInfoAsync_ShouldThrowUserFriendlyException_WhenSLABasicDataRequired()
//    {
//        // Arrange
//        var model = GetSeedCreateBasicInfoDto();
//        model = null;
//        _mockLocalizer["SLABasicDataRequired"].Returns(new LocalizedString("", ""));

//        // Act && Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateBasicInfoAsync(model));
//        Assert.Equal(_mockLocalizer["SLABasicDataRequired"], exception.Message);
//    }

//    //[Fact]
//    //public async Task ValidateBasicInfoAsync_ShouldThrowUserFriendlyException_WhenSLATitleExist()
//    //{
//    //    // Arrange
//    //    Guid id = Guid.NewGuid();
//    //    var model = GetSeedCreateBasicInfoDto();
//    //    _mockLocalizer["SLATitleExist"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockRepository.IsTitleExist(model.TitleAr, model.TitleEn, id).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateBasicInfoAsync(model, id));
//    //    Assert.Equal(_mockLocalizer["SLATitleExist"], exception.Message);
//    //}

//    [Fact]
//    public async Task ValidateBasicInfoAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleNotFound()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        var model = GetSeedCreateBasicInfoDto();
//        _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsTitleExist(model.TitleAr, model.TitleEn, id).Returns(false);
//        _mockBusinessScheduleRepository.GetBusinessScheduleByIdAsync(model.BusinessScheduleId).ReturnsNull();
//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateBasicInfoAsync(model, id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region ValidateTimeConfigurations cycle tests

//    #region Business

//    [Fact]
//    public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeConfigRequired()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model = null;
//        _mockLocalizer["SLATimeConfigRequired"].Returns(new LocalizedString("", ""));

//        // Act && Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeConfigRequired"], exception.Message);
//    }

//    //[Fact]
//    //public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLAPriorityInvalidValue()
//    //{
//    //    // Arrange
//    //    var model = GetSeedTimeConfigurationDto();
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAPriorityInvalidValue"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    _mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync([.. model.Priorities.Select(p => p.PriorityId)]).Returns(false);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAPriorityInvalidValue"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForDays()
//    //{
//    //    // Arrange
//    //    var model = GetSeedTimeConfigurationDto();
//    //    model.Priorities[0].TimeConfigurations.ToList()[0].Days = -1;
//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    //}

//    [Fact]
//    public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForHour()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Priorities[0].TimeConfigurations.ToList()[0].Hours = -1;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    }

//    [Fact]
//    public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeNegativeForMinute()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Priorities[0].TimeConfigurations.ToList()[0].Minutes = -1;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLATimeNegativeNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeNegativeNotAllowed"], exception.Message);
//    }

//    [Fact]
//    public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForFirstResponseTime()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();
//        model.Priorities[0].TimeConfigurations.ToList()[0].Days = null;
//        model.Priorities[0].TimeConfigurations.ToList()[0].Hours = null;
//        model.Priorities[0].TimeConfigurations.ToList()[0].Minutes = null;

//        _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//        // Act
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//        Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    }

//    //[Fact]
//    //public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLATimeZeroNotAllowedForResolutionTime()
//    //{
//    //    // Arrange
//    //    var model = GetSeedTimeConfigurationDto();
//    //    model.Priorities[0].TimeConfigurations.ToList()[1].Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.ResolutionTime;
//    //    model.Priorities[0].TimeConfigurations.ToList()[1].Days = null;
//    //    model.Priorities[0].TimeConfigurations.ToList()[1].Hours = null;
//    //    model.Priorities[0].TimeConfigurations.ToList()[1].Minutes = null;

//    //    _mockLocalizer["SLATimeZeroNotAllowed"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLATimeZeroNotAllowed"], exception.Message);
//    //}

//    //[Fact]
//    //public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLAResolutionTimeMustBeGreaterOrEqual()
//    //{
//    //    // Arrange
//    //    var model = GetSeedTimeConfigurationDto();
//    //    model.Priorities[0].TimeConfigurations.ToList()[0].Days = 3;
//    //    model.Priorities[0].TimeConfigurations.ToList()[0].Hours = 3;
//    //    model.Priorities[0].TimeConfigurations.ToList()[0].Minutes = 3;

//    //    var businessSchedule = GetSeedBusinessSchedule();
//    //    _mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"].Returns(new LocalizedString("", ""));

//    //    // Act
//    //    //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);

//    //    // Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAResolutionTimeMustBeGreaterOrEqual"], exception.Message);
//    //}

//    [Fact]
//    public async Task ValidateTimeConfigurationsAsync_ShouldThrowUserFriendlyException_WhenSLAStatusMappingInvalid()
//    {
//        // Arrange
//        var model = GetSeedTimeConfigurationDto();

//        _mockLocalizer["SLAStatusMappingInvalid"].Returns(new LocalizedString("", ""));

//        // Act
//        //_mockTicketPriorityRepository.AreAllTicketPrioritiesActiveAsync(Arg.Any<List<int>>()).Returns(true);
//        _mockSubTicketStatusRepository.AreAllSubStatusesActiveAsync(([.. model.Statuses.Select(s => s.SubStatusId)])).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateTimeConfigurationsAsync(model));
//        Assert.Equal(_mockLocalizer["SLAStatusMappingInvalid"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region ValidateConditions cycle tests

//    #region Business

//    //[Fact]
//    //public async Task ValidateConditionsAsync_ShouldThrowUserFriendlyException_WhenSLAConditionTypeDuplicate()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateConditionDto();
//    //    model =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "0"
//    //            },
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.SLAVersion.ConditionOperation.Equal,
//    //                Values = "1"
//    //            },

//    //        ];
//    //    _mockLocalizer["SLAConditionTypeDuplicate"].Returns(new LocalizedString("", ""));

//    //    // Act && Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateConditionsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionTypeDuplicate"], exception.Message);
//    //}

//    [Fact]
//    public async Task ValidateConditionsAsync_ShouldThrowUserFriendlyException_WhenSLAConditionInvalidTicketType()
//    {
//        // Arrange
//        var model = GetSeedCreateConditionDto();
//        model =
//            [
//                new()
//                {
//                    Type = Shared.Domain.Enums.SLA.SLAConditionType.TicketType,
//                    Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//                    Values = "1"
//                }

//            ];
//        _mockLocalizer["SLAConditionInvalidTicketType"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockTicketTypepository.AreAllTicketTypesActiveAsync([.. model.Select(c => c.Values)]).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateConditionsAsync(model));
//        Assert.Equal(_mockLocalizer["SLAConditionInvalidTicketType"], exception.Message);
//    }

//    [Fact]
//    public async Task ValidateConditionsAsync_ShouldThrowUserFriendlyException_WhenSLAGroupInvalidValue()
//    {
//        // Arrange
//        var model = GetSeedCreateConditionDto();
//        model =
//            [
//                new()
//                {
//                    Type = Shared.Domain.Enums.SLA.SLAConditionType.TicketAssignedGroup,
//                    Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//                    Values = "1"
//                }

//            ];
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["SLAGroupInvalidValue"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockGroupRepository.AreAllGroupsActiveAsync([.. model.Select(c => c.Values)]).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateConditionsAsync(model));
//        Assert.Equal(_mockLocalizer["SLAGroupInvalidValue"], exception.Message);
//    }

//    [Fact]
//    public async Task ValidateConditionsAsync_ShouldThrowUserFriendlyException_WhenSLATagInvalidValue()
//    {
//        // Arrange
//        var model = GetSeedCreateConditionDto();
//        model =
//            [
//                new()
//                {
//                    Type = Shared.Domain.Enums.SLA.SLAConditionType.TicketTags,
//                    Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//                    Values = "1"
//                }

//            ];
//        _mockLocalizer["SLATagInvalidValue"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockTagRepository.AreAllTagsActiveAsync([.. model.Select(c => c.Values)]).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateConditionsAsync(model));
//        Assert.Equal(_mockLocalizer["SLATagInvalidValue"], exception.Message);
//    }

//    //[Fact]
//    //public async Task ValidateConditionsAsync_ShouldThrowUserFriendlyException_WhenSLAConditionUnknownVariable()
//    //{
//    //    // Arrange
//    //    var model = GetSeedCreateConditionDto();
//    //    model =
//    //        [
//    //            new()
//    //            {
//    //                Type = Shared.Domain.Enums.SLAVersion.SLAConditionType.TicketChannel,
//    //                Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//    //                Values = "1"
//    //            }

//    //        ];
//    //    _mockLocalizer["SLAConditionUnknownVariable"].Returns(new LocalizedString("", ""));

//    //    // Act && Assert
//    //    var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ValidateConditionsAsync(model));
//    //    Assert.Equal(_mockLocalizer["SLAConditionUnknownVariable"], exception.Message);
//    //}

//    #endregion

//    #endregion

//    #region Data seed methods

//    private static CreateSlaDto GetSeedCreateSlaDto()
//    {
//        return new()
//        {
//            BasicInfo = GetSeedCreateBasicInfoDto(),
//            TimeConfigurations = GetSeedTimeConfigurationDto(),
//            Conditions = GetSeedCreateConditionDto()
//        };
//    }
//    private static UpdateSlaDto GetSeedUpdateSlaDto() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            BasicInfo = GetSeedCreateBasicInfoDto(),
//            TimeConfigurations = GetSeedTimeConfigurationDto(),
//            Conditions = GetSeedCreateConditionDto()
//        };
//    private static CreateBasicInfoDto GetSeedCreateBasicInfoDto()
//    {
//        return new()
//        {
//            BusinessScheduleId = Guid.NewGuid(),
//            TitleAr = "نموذج الاختبار",
//            TitleEn = "Test Form",
//            DescriptionAr = "وصف النموذج باللغة العربية",
//            DescriptionEn = "Form description in English",
//            IsActive = true,
//            Channal = Shared.Domain.Enums.Survey.SurveyFormChannal.Conversation,
//            HourType = Shared.Domain.Enums.Survey.HoursType.CalendarHours,
//            OperationTimeType = Shared.Domain.Enums.Survey.OperationTimeType.BasicTime
//        };
//    }
//    private static TimeConfigurationDto GetSeedTimeConfigurationDto()
//    {
//        return new()
//        {
//            Priorities = GetSeedCreatePriorityConfigurationDto(),
//            Statuses = GetSeedCreateStatusConfigurationDto()
//        };
//    }
//    private static List<CreatePriorityConfigurationDto> GetSeedCreatePriorityConfigurationDto()
//    {
//        return [
//            new()
//            {
//                PriorityId = 1,
//                TimeConfigurations =
//                [
//                    new()
//                    {
//                        Days = 1,
//                        Hours = 1,
//                        Minutes = 1,
//                        Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.FirstResponseTime
//                    },
//                    new()
//                    {
//                        Days = 2,
//                        Hours = 2,
//                        Minutes = 2,
//                        Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.ResolutionTime
//                    }
//                ]
//             }
//               ];
//    }
//    private static List<CreateStatusConfigurationDto> GetSeedCreateStatusConfigurationDto()
//    {
//        return
//            [
//            new()
//            {
//                SubStatusId = 1,
//                Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.FirstResponseTime
//            },
//            new()
//            {
//                SubStatusId = 2,
//                Type = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.ResolutionTime
//            }
//            ];
//    }
//    private static List<CreateConditionDto> GetSeedCreateConditionDto()
//    {
//        return
//            [
//                new()
//                {
//                    Type = Shared.Domain.Enums.SLA.SLAConditionType.TicketSource,
//                    Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//                    Values = "96,97"
//                },
//                new()
//                {
//                    Type = Shared.Domain.Enums.SLA.SLAConditionType.TicketSource,
//                    Operation = Shared.Domain.Enums.Shared.ConditionOperation.Equal,
//                    Values = "96,98"
//                },

//            ];
//    }

//    private static CreateEsclationOrRemainderDto GetSeedCreateEsclationOrRemainderDto() =>
//        new()
//        {
//            SLAId = Guid.NewGuid(),
//            EscalationsOrReminders = [GetSeedEscalationOrReminderDto()]
//        };
//    private static EscalationOrReminderDto GetSeedEscalationOrReminderDto() =>
//        new()
//        {
//            Name = "Test Escalation",
//            ConfigurationType = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.FirstResponseTime,
//            MarginTimeDay = 0,
//            MarginTimeHour = 0,
//            MarginTimeMinute = 0,
//            IsEscalation = true,
//            Actions = [GetSeedCreateSlaEscalationActionDto()]

//        };
//    private static CreateSlaEscalationActionDto GetSeedCreateSlaEscalationActionDto() =>
//        new()
//        {
//            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.Email,
//            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//        };

//    private static UpdateEsclationOrRemainderDto GetSeedUpdateEsclationOrRemainderDto() =>
//        new()
//        {
//            SLAId = Guid.NewGuid(),
//            EscalationsOrReminders = [GetSeedEscalationsOrRemindersUpdateData()]
//        };
//    private static EscalationsOrRemindersUpdateData GetSeedEscalationsOrRemindersUpdateData() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            Name = "Test Escalation",
//            ConfigurationType = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.FirstResponseTime,
//            MarginTimeDay = 0,
//            MarginTimeHour = 0,
//            MarginTimeMinute = 0,
//            IsEscalation = true,
//            Actions = [GetSeedUpdateSlaEscalationActionDto()]

//        };
//    private static UpdateSlaEscalationActionDto GetSeedUpdateSlaEscalationActionDto() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            ActionType = Shared.Domain.Enums.SLA.BusinessActionType.Email,
//            Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//        };

//    private static SLAEscalation GetSeedSLAEscalation() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            SLAVersionId = Guid.NewGuid(),
//            ConfigurationType = Shared.Domain.Enums.SLA.SLAStatusConfigurationTypes.FirstResponseTime,
//            MarginTimeDay = 0,
//            MarginTimeHour = 0,
//            MarginTimeMinute = 0,
//            IsEscalation = true,
//            Name = "Test Escalation",
//            IsActive = true
//        };

//    private static List<SLAEscalationAction> GetSeedListOfSLAEscalationsActions()
//    {
//        return [
//            new()
//            {
//                Id = Guid.NewGuid(),
//                SLAEscalationId = Guid.NewGuid(),
//                ActionType = Shared.Domain.Enums.SLA.BusinessActionType.Email,
//                Content = "{\"subject\":\"Test Subject\",\"body\":\"Test Body\"}"
//            }
//            ];
//    }


//    private static CreateUpdateBusinessHolidaysDto GetSeedCreateUpdateBusinessHolidaysDto()
//    {
//        return new()
//        {
//            ScheduleId = Guid.NewGuid(),
//            Holidays =
//            [
//                new() {
//                    DateFrom =DateTime.Now.Date.AddHours(1),
//                    DateTo = DateTime.Now.Date.AddHours(2),
//                    TitleAr = "عيد رأس السنة",
//                    TitleEn = "New Year's Day",
//                    RepeatAnnually = true,
//                    IsOneDay = true
//                }
//            ]
//        };
//    }
//    private static BusinessSchedule GetSeedBusinessSchedule() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            TitleAr = "نموذج الاختبار",
//            TitleEn = "Test Form",
//            DescriptionAr = "وصف النموذج باللغة العربية",
//            DescriptionEn = "Form description in English",
//            TwentyFourSeven = false,
//            IsActive = true,
//            IsDefault = false,
//            ZoneId = 1,
//            Zone = new CountryZone
//            {
//                Id = 1,
//                Name = "Test Zone",
//                TimeZone = "UTC",
//            },

//        };
//    private static CountryZone GetSeedCountryZone() =>
//    new()
//    {
//        Id = 1,
//        Name = "Test Zone",
//        TimeZone = "UTC"
//    };
//    private static SLABasicInfo GetSeedSLABasicInfo() =>
//    new()
//    {
//        Id = Guid.NewGuid(),
//        IsActive = false,
//        Versions = new List<SLAVersion>
//        {
//            new()
//            {
//                Id = Guid.NewGuid(),
//                IsCurrent = true,
//                TitleAr = "نموذج الاختبار",
//                TitleEn = "Test Form",
//                DescriptionAr = "وصف النموذج باللغة العربية",
//                DescriptionEn = "Form description in English",
//                HourType = Shared.Domain.Enums.Survey.HoursType.CalendarHours
//            }
//        }
//    };

//    #endregion
//}
