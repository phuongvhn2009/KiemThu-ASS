using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Tests;

[TestFixture]
[Category("Register")]
public class RegisterValidationTests : BaseTest
{
    [Test, TestCaseSource(typeof(TestDataReader), nameof(TestDataReader.LoadRegisterValidationCases))]
    [Description("Kiem thu rang buoc du lieu form dang ky tai khoan (/Account/Register) sau tham dinh AI")]
    public void DangKy_KiemThuValidation(RegisterValidationCase data)
    {
        var registerPage = new RegisterPage(Driver, Config.TimeoutSeconds)
            .MoTrang(Config.BaseUrl)
            .DienThongTinVaGui(data.HoVaTen, data.SoDienThoai, data.Email, data.Password, data.ConfirmPassword);

        Assert.That(registerPage.DangOTrangDangKy(), Is.True);
        Assert.That(registerPage.LayLoiTruong(data.TargetField), Does.Contain(data.ExpectedErrorContains));
    }
}
