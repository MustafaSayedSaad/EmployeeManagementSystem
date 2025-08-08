//using Application.CustomAttributes;
//using Application.Services.EmployeeManagement;
//using Application.Services.EmployeeManagement.Dtos;
//using Domain;

//namespace UnitTest.Services;

//public class EmployeeServiceTests : UnitTestService
//{
//    private readonly IUnitOfWork _mockUOW;
//    private readonly IMapper _mockMapper;

//    private readonly EmployeeService _service;

//    public EmployeeServiceTests()
//    {
//        _mockUOW = Substitute.For<IUnitOfWork>();
//        _mockMapper = Substitute.For<IMapper>();

//        _service = new EmployeeService(_mockUOW, _mockMapper);
//    }

//    #region Create cycle tests

//    #region Annotations

//    //Check if prop is empty
//    [Fact]
//    public async Task CreateAsync_ShouldThrowUserFriendlyException_WhenNameIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateEmployeeDto();
//        model.Name = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.Name);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }


//    //Check other
//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.TitleAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.TitleEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenDescriptionArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.DescriptionAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.DescriptionAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenDescriptionEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.DescriptionEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.DescriptionEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleAlreadyExist()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        _mockLocalizer["BusinessScheduleAlreadyExist"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleAlreadyExist"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenCountryZoneNotFound()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        _mockLocalizer["CountryZoneNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["CountryZoneNotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleZoneAlreadyExists()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleZoneAlreadyExists"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleZoneAlreadyExists"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenNotTwentyFourSevenAndWorkingHoursIsNull()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.WorkingHours = null;
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleWorkingHoursRequired"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenNotTwentyFourSevenAndWorkingHoursIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.WorkingHours = [];
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleWorkingHoursRequired"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleWorkingHoursDublicatedDays()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.WorkingHours = [
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(9, 0, 0),
//                    TimeTo = new TimeSpan(17, 0, 0)
//                },
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(9, 0, 0),
//                    TimeTo = new TimeSpan(17, 0, 0)
//                },
//            ];

//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleWorkingHoursDublicatedDays"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursDublicatedDays"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTimeToMustBeGreater()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.WorkingHours = [
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(17, 0, 0),
//                    TimeTo = new TimeSpan(9, 0, 0)
//                },
//            ];

//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["EndTimeMustBeGreater"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["EndTimeMustBeGreater"], exception.Message);
//    }

//    [Fact]
//    public async Task CreateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenWorkingHoursNotAllowedIn247Mode()
//    {
//        // Arrange
//        var model = GetSeedCreateBusinessScheduleDto();
//        model.TwentyFourSeven = true;
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["WorkingHoursNotAllowedIn247Mode"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(false);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.CreateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["WorkingHoursNotAllowedIn247Mode"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region Update cycle tests

//    #region Annotations

//    //Check if prop is null
//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleArIsNull()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleAr = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsNull()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleEn = null;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check if prop is empty
//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleArIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleAr = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleEnIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleEn = string.Empty;

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new NotNullOrEmptyAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotNull(displayName), exception.Message, true);
//    }

//    //Check other
//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleArNotArabicText()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleAr = "test";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new ArabicStringAttribute(), model.TitleAr);

//        // Assert
//        Assert.Equal(EnglishMessages.NotEnglish(displayName), exception.Message, true);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTitleEnNotEnglishText()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TitleEn = "اختبار";

//        // Act
//        var (exception, displayName) = await GetAnnotationExceptionAsync(model, new EnglishStringAttribute(), model.TitleEn);

//        // Assert
//        Assert.Equal(EnglishMessages.NotArabic(displayName), exception.Message, true);
//    }

//    #endregion

//    #region Business

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleAlreadyExist()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        _mockLocalizer["BusinessScheduleAlreadyExist"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn, model.Id).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleAlreadyExist"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenCountryZoneNotFound()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        _mockLocalizer["CountryZoneNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["CountryZoneNotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleZoneAlreadyExists()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleZoneAlreadyExists"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn, model.Id).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId, model.Id).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleZoneAlreadyExists"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleNotFound()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        var countryZone = GetSeedCountryZone();
//        _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    }


//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenWorkingHoursNotAllowedIn247Mode()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.TwentyFourSeven = true;
//        var countryZone = GetSeedCountryZone();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["WorkingHoursNotAllowedIn247Mode"].Returns(new LocalizedString("", ""));
//        _mockMapper.Map<BusinessSchedule>(model).Returns(businessSchedule);

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["WorkingHoursNotAllowedIn247Mode"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenNotTwentyFourSevenAndWorkingHoursIsNull()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.WorkingHours = null;
//        var countryZone = GetSeedCountryZone();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessScheduleWorkingHoursRequired"].Returns(new LocalizedString("", ""));
//        _mockMapper.Map<BusinessSchedule>(model).Returns(businessSchedule);

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenNotTwentyFourSevenAndWorkingHoursIsEmpty()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.WorkingHours = [];
//        var countryZone = GetSeedCountryZone();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessScheduleWorkingHoursRequired"].Returns(new LocalizedString("", ""));
//        _mockMapper.Map<BusinessSchedule>(model).Returns(businessSchedule);

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleWorkingHoursDublicatedDays()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.WorkingHours = [
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(9, 0, 0),
//                    TimeTo = new TimeSpan(17, 0, 0)
//                },
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(9, 0, 0),
//                    TimeTo = new TimeSpan(17, 0, 0)
//                },
//            ];
//        var countryZone = GetSeedCountryZone();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessScheduleWorkingHoursDublicatedDays"].Returns(new LocalizedString("", ""));
//        _mockMapper.Map<BusinessSchedule>(model).Returns(businessSchedule);

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleWorkingHoursDublicatedDays"], exception.Message);
//    }

//    [Fact]
//    public async Task UpdateBusinessScheduleAsync_ShouldThrowUserFriendlyException_WhenTimeToMustBeGreater()
//    {
//        // Arrange
//        var model = GetSeedUpdateBusinessScheduleDto();
//        model.WorkingHours = [
//                new BusinessWorkingHourDto
//                {
//                    Day = DayOfWeek.Saturday,
//                    TimeFrom = new TimeSpan(17, 0, 0),
//                    TimeTo = new TimeSpan(9, 0, 0)
//                },
//            ];
//        var countryZone = GetSeedCountryZone();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["EndTimeMustBeGreater"].Returns(new LocalizedString("", ""));
//        _mockMapper.Map<BusinessSchedule>(model).Returns(businessSchedule);

//        // Act
//        _mockRepository.IsDuplicatedTitle(model.TitleAr, model.TitleEn).Returns(false);
//        _mockCountryZoneRepository.GetById(model.ZoneId).Returns(countryZone);
//        _mockRepository.IsDuplicatedZone(model.ZoneId).Returns(true);
//        _mockRepository.GetById(model.Id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.UpdateBusinessScheduleAsync(model));
//        Assert.Equal(_mockLocalizer["EndTimeMustBeGreater"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region Delete cycle tests

//    #region Business

//    [Fact]
//    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenBusinessScheduleNotFound()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task DeleteAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleDefaultCannotBeDeleted()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        var businessSchedule = GetSeedBusinessSchedule();
//        businessSchedule.IsDefault = true;
//        _mockLocalizer["BusinessScheduleDefaultCannotBeDeleted"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.DeleteAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleDefaultCannotBeDeleted"], exception.Message);
//    }

//    [Fact]
//    public async Task DeleteAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleIsRelatedToSLACannotBeDeleted()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessScheduleIsRelatedToSLACannotBeDeleted"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).Returns(businessSchedule);
//        _mockSLABasicInfoRepository.IsExistsBySchedualId(businessSchedule.Id).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.DeleteAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleIsRelatedToSLACannotBeDeleted"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region ActivateDeactivate cycle tests

//    #region Business

//    [Fact]
//    public async Task ActivateDeactivateAsync_ShouldThrowNotFoundException_WhenBusinessScheduleNotFound()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.ActivateDeactivateAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task ActivateDeactivateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleDefaultCannotBeDeactivated()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        var businessSchedule = GetSeedBusinessSchedule();
//        businessSchedule.IsDefault = true;
//        _mockLocalizer["BusinessScheduleDefaultCannotBeDeactivated"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ActivateDeactivateAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleDefaultCannotBeDeactivated"], exception.Message);
//    }

//    [Fact]
//    public async Task ActivateDeactivateAsync_ShouldThrowUserFriendlyException_WhenBusinessScheduleIsRelatedToSLACannotBeDeactivated()
//    {
//        // Arrange
//        Guid id = Guid.NewGuid();
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessScheduleIsRelatedToSLACannotBeDeactivated"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetById(id).Returns(businessSchedule);
//        _mockSLABasicInfoRepository.IsExistsBySchedualId(businessSchedule.Id).Returns(true);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.ActivateDeactivateAsync(id));
//        Assert.Equal(_mockLocalizer["BusinessScheduleIsRelatedToSLACannotBeDeactivated"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region AssignBusinessHolidays cycle tests

//    #region Business

//    [Fact]
//    public async Task AssignBusinessHolidaysAsync_ShouldThrowNotFoundException_WhenBusinessScheduleNotFound()
//    {
//        // Arrange
//        var model = GetSeedCreateUpdateBusinessHolidaysDto();
//        _mockLocalizer["BusinessScheduleNotFound"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdIncludesHolidays(model.ScheduleId).ReturnsNull();

//        // Assert
//        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.AssignBusinessHolidaysAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessScheduleNotFound"], exception.Message);
//    }

//    [Fact]
//    public async Task AssignBusinessHolidaysAsync_ShouldThrowUserFriendlyException_WhenBusinessHolidayDateToRequired()
//    {
//        // Arrange
//        var model = GetSeedCreateUpdateBusinessHolidaysDto();
//        model.Holidays[0].DateTo = null;
//        model.Holidays[0].IsOneDay = false;
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessHolidayDateToRequired"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdIncludesHolidays(model.ScheduleId).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.AssignBusinessHolidaysAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessHolidayDateToRequired"], exception.Message);
//    }

//    [Fact]
//    public async Task AssignBusinessHolidaysAsync_ShouldThrowUserFriendlyException_WhenBusinessHolidayDateFromInPast()
//    {
//        // Arrange
//        var model = GetSeedCreateUpdateBusinessHolidaysDto();
//        model.Holidays[0].DateFrom = DateTime.Now.Date.AddDays(-1);
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessHolidayDateFromInPast"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdIncludesHolidays(model.ScheduleId).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.AssignBusinessHolidaysAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessHolidayDateFromInPast"], exception.Message);
//    }

//    [Fact]
//    public async Task AssignBusinessHolidaysAsync_ShouldThrowUserFriendlyException_WhenBusinessHolidayDateToBeforeDateFrom()
//    {
//        // Arrange
//        var model = GetSeedCreateUpdateBusinessHolidaysDto();
//        model.Holidays[0].DateFrom = DateTime.Now.Date.AddDays(5);
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessHolidayDateToBeforeDateFrom"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdIncludesHolidays(model.ScheduleId).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.AssignBusinessHolidaysAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessHolidayDateToBeforeDateFrom"], exception.Message);
//    }

//    [Fact]
//    public async Task AssignBusinessHolidaysAsync_ShouldThrowUserFriendlyException_WhenBusinessHolidaysIntersected()
//    {
//        // Arrange
//        var model = GetSeedCreateUpdateBusinessHolidaysDto();
//        model.Holidays = [
//                new() {
//                    DateFrom =DateTime.Now.Date,
//                    DateTo = DateTime.Now.Date.AddDays(1),
//                    TitleAr = "عيد رأس السنة",
//                    TitleEn = "New Year's Day",
//                    RepeatAnnually = true,
//                    IsOneDay = true
//                },
//                new() {
//                    DateFrom =DateTime.Now.Date,
//                    DateTo = DateTime.Now.Date.AddDays(1),
//                    TitleAr = "1 عيد رأس السنة",
//                    TitleEn = "New Year's Day 1",
//                    RepeatAnnually = true,
//                    IsOneDay = true
//                }
//            ];
//        var businessSchedule = GetSeedBusinessSchedule();
//        _mockLocalizer["BusinessHolidaysIntersected"].Returns(new LocalizedString("", ""));

//        // Act
//        _mockRepository.GetByIdIncludesHolidays(model.ScheduleId).Returns(businessSchedule);

//        // Assert
//        var exception = await Assert.ThrowsAsync<UserFriendlyException>(() => _service.AssignBusinessHolidaysAsync(model));
//        Assert.Equal(_mockLocalizer["BusinessHolidaysIntersected"], exception.Message);
//    }

//    #endregion

//    #endregion

//    #region Data seed methods

//    private static CreateEmployeeDto GetSeedCreateEmployeeDto() =>
//        new()
//        {
//            Name = "Test Employee",
//            Email = "test@gmail.com",
//            HireDate = DateTime.Now.Date,
//            Status = Domain.SD.Enums.EmployeeStatus.Active,
//            DepartmentId = Guid.NewGuid()
//        };

//    private static UpdateEmployeeDto GetSeedUpdateEmployeeDto() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            Name = "Test Employee",
//            Email = "test@gmail.com",
//            HireDate = DateTime.Now.Date,
//            Status = Domain.SD.Enums.EmployeeStatus.Active,
//            DepartmentId = Guid.NewGuid()
//        };

//    private static Employee GetSeedEmployee() =>
//        new()
//        {
//            Id = Guid.NewGuid(),
//            Name = "Test Employee",
//            Email = "test@gmail.com",
//            HireDate = DateOnly.FromDateTime(DateTime.Now),
//            Status = Domain.SD.Enums.EmployeeStatus.Active,
//            DepartmentId = Guid.NewGuid()
//        };



//    #endregion
//}
