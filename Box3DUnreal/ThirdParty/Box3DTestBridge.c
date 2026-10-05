#include "Box3DTestBridge.h"

#include <stddef.h>

extern int AllocatorTest(void);
extern int BitTest(void);
extern int BodyTest(void);
extern int BodyQueryTest(void);
extern int CollisionTest(void);
extern int CompoundTest(void);
extern int ContainerTest(void);
extern int DeterminismTest(void);
extern int DistanceTest(void);
extern int HeightFieldTest(void);
extern int HullTest(void);
extern int IdTest(void);
extern int JointTest(void);
extern int LargeWorldTest(void);
extern int ManifoldTest(void);
extern int MathTest(void);
extern int MoverTest(void);
extern int NameCacheTest(void);
extern int RecordingTest(void);
extern int ShapeTest(void);
extern int TableTest(void);
extern int WorldTest(void);

typedef int (*b3TestFunction)(void);

typedef struct b3UnrealTestEntry
{
	const char* name;
	b3TestFunction function;
} b3UnrealTestEntry;

static const b3UnrealTestEntry g_tests[] = {
	{ "Allocator", AllocatorTest },
	{ "BitSet", BitTest },
	{ "Body", BodyTest },
	{ "BodyQuery", BodyQueryTest },
	{ "Collision", CollisionTest },
	{ "Compound", CompoundTest },
	{ "Container", ContainerTest },
	{ "Determinism", DeterminismTest },
	{ "Distance", DistanceTest },
	{ "HeightField", HeightFieldTest },
	{ "Hull", HullTest },
	{ "Id", IdTest },
	{ "Joint", JointTest },
	{ "LargeWorld", LargeWorldTest },
	{ "Manifold", ManifoldTest },
	{ "Math", MathTest },
	{ "Mover", MoverTest },
	{ "NameCache", NameCacheTest },
	{ "Recording", RecordingTest },
	{ "Shape", ShapeTest },
	{ "Table", TableTest },
	{ "World", WorldTest },
};

int b3UnrealGetTestCount(void)
{
	return (int)(sizeof(g_tests) / sizeof(g_tests[0]));
}

const char* b3UnrealGetTestName(int index)
{
	return 0 <= index && index < b3UnrealGetTestCount() ? g_tests[index].name : NULL;
}

int b3UnrealRunTest(int index)
{
	return 0 <= index && index < b3UnrealGetTestCount() ? g_tests[index].function() : 1;
}
