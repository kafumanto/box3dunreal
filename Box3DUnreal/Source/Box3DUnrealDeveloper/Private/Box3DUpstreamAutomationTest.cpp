#if WITH_DEV_AUTOMATION_TESTS

#include "Box3DConversion.h"
#include "Misc/AutomationTest.h"

#include <Box3DTestBridge.h>

IMPLEMENT_COMPLEX_AUTOMATION_TEST(
	FBox3DUpstreamAutomationTest,
	"Box3D.Upstream",
	EAutomationTestFlags_ApplicationContextMask | EAutomationTestFlags::EngineFilter)

void FBox3DUpstreamAutomationTest::GetTests(
	TArray<FString>& OutBeautifiedNames,
	TArray<FString>& OutTestCommands) const
{
	const int32 TestCount = b3UnrealGetTestCount();
	for (int32 TestIndex = 0; TestIndex < TestCount; ++TestIndex)
	{
		const char* UpstreamName = b3UnrealGetTestName(TestIndex);
		OutBeautifiedNames.Emplace(UTF8_TO_TCHAR(UpstreamName));
		OutTestCommands.Emplace(FString::FromInt(TestIndex));
	}
}

bool FBox3DUpstreamAutomationTest::RunTest(const FString& Parameters)
{
	const int32 TestIndex = FCString::Atoi(*Parameters);
	const char* UpstreamName = b3UnrealGetTestName(TestIndex);
	if (UpstreamName == nullptr)
	{
		AddError(FString::Printf(TEXT("Invalid Box3D upstream test index: %s"), *Parameters));
		return false;
	}

	// Upstream tests use Box3D's native units. Keep this independent of the
	// project-wide Unreal-centimetre conversion setting.
	Box3D::FScopedLengthUnits NativeUnits(1.0f);
	const int Result = b3UnrealRunTest(TestIndex);
	if (Result != 0)
	{
		AddError(FString::Printf(TEXT("Box3D upstream test '%s' failed with code %d"),
			UTF8_TO_TCHAR(UpstreamName), Result));
	}

	return Result == 0;
}

#endif
